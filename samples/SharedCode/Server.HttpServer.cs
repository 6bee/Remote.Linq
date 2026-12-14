// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

#nullable enable
namespace Server;

using Common;
using Remote.Linq.Expressions;
using System.Net;

public sealed class HttpServer : IDisposable, IAsyncDisposable
{
    private readonly HttpListener _server = new();
    private readonly CancellationTokenSource _shutdown = new();

    private readonly object _sync = new();
    private readonly HashSet<Task> _requests = new();

    private Task? _serverTask;
    private int _disposed;

    public HttpServer(int port)
    {
        if (port is < 1 or > 65535)
        {
            throw new ArgumentOutOfRangeException(nameof(port));
        }

        _server.Prefixes.Add($"http://+:{port}/queryservice/");
    }

    public void RunService<TRequest, TResponse>(Func<TRequest, CancellationToken, ValueTask<TResponse>> asyncRequestHandler)
    {
        ArgumentNullException.ThrowIfNull(asyncRequestHandler);

        lock (_sync)
        {
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

            if (_serverTask != null)
            {
                throw new InvalidOperationException("Server already started.");
            }

            _server.Start();

            _serverTask = AcceptLoopAsync(asyncRequestHandler, _shutdown.Token);
        }
    }

    public void RunQueryService<TResult>(Func<Expression, CancellationToken, ValueTask<TResult>> asyncRequestHandler)
    {
        RunService(asyncRequestHandler);
    }

    private async Task AcceptLoopAsync<TRequest, TResponse>(
        Func<TRequest, CancellationToken, ValueTask<TResponse>> handler,
        CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var context = await _server.GetContextAsync()
                    .ConfigureAwait(false);

                var task = ProcessRequestAsync(context, handler, cancellationToken);

                lock (_sync)
                {
                    _requests.Add(task);
                }

                _ = task.ContinueWith(
                    t =>
                    {
                        lock (_sync)
                        {
                            _requests.Remove(t);
                        }
                    },
                    CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default);
            }
        }
        catch (HttpListenerException) when (cancellationToken.IsCancellationRequested)
        {
            // Expected when the listener is stopped.
        }
        catch (ObjectDisposedException) when (cancellationToken.IsCancellationRequested)
        {
            // Expected when the listener is disposed.
        }
        finally
        {
            Task[] pending;

            lock (_sync)
            {
                pending = [.. _requests];
            }

            await Task.WhenAll(pending).ConfigureAwait(false);
        }
    }

    private static async Task ProcessRequestAsync<TRequest, TResponse>(
        HttpListenerContext context,
        Func<TRequest, CancellationToken, ValueTask<TResponse>> handler,
        CancellationToken cancellationToken)
    {
        try
        {
            using var inStream = context.Request.InputStream;

            var request = await inStream.ReadAsync<TRequest>()
                .ConfigureAwait(false);

            var response = await handler(request, cancellationToken)
                .ConfigureAwait(false);

            context.Response.StatusCode = 200;

            await context.Response.OutputStream
                .WriteAsync(response)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            context.Response.StatusCode = 503;
        }
        catch (Exception)
        {
            context.Response.StatusCode = 500;

            try
            {
                var error = System.Text.Encoding.UTF8.GetBytes(
                    "Internal server error.");

                await context.Response.OutputStream.WriteAsync(error)
                    .ConfigureAwait(false);
            }
            catch
            {
                // Client may have disconnected.
            }
        }
        finally
        {
            context.Response.Close();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        _shutdown.Cancel();
        _server.Close();

        Task? serverTask;

        lock (_sync)
        {
            serverTask = _serverTask;
        }

        if (serverTask != null)
        {
            await serverTask.ConfigureAwait(false);
        }

        _shutdown.Dispose();
    }

    public void Dispose()
    {
        DisposeAsync().AsTask().GetAwaiter().GetResult();
    }
}
