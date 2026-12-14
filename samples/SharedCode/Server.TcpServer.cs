// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

#nullable enable
namespace Server;

using Common;
using Remote.Linq.Expressions;
using System.IO;
using System.Net;
using System.Net.Sockets;

public sealed class TcpServer(string ip, int port) : IAsyncDisposable
{
    private readonly TcpListener _server = new(IPAddress.Parse(ip), port);
    private readonly CancellationTokenSource _shutdown = new();

    private readonly object _sessionsLock = new();
    private readonly Dictionary<int, Task> _sessions = [];

    private Task? _runTask;
    private int _nextSessionId;
    private volatile bool _disposed;

    public TcpServer(int port)
        : this("127.0.0.1", port)
    {
    }

    public Task RunServiceAsync<TRequest, TResponse>(
        Func<TRequest, TResponse> requestHandler,
        CancellationToken cancellationToken = default)
        => RunAsyncService<TRequest, TResponse>((request, ct) => new ValueTask<TResponse>(requestHandler(request)), cancellationToken);

    public Task RunAsyncService<TRequest, TResponse>(
        Func<TRequest, CancellationToken, ValueTask<TResponse>> asyncRequestHandler,
        CancellationToken cancellationToken = default)
    {
        asyncRequestHandler.AssertNotNull();

        ObjectDisposedException.ThrowIf(_disposed, this);

        lock (_sessionsLock)
        {
            if (_runTask is not null)
            {
                throw new InvalidOperationException("Server is already running.");
            }

            _runTask = RunCoreAsync(asyncRequestHandler, cancellationToken);

            return _runTask;
        }
    }

    private async Task RunCoreAsync<TRequest, TResponse>(
        Func<TRequest, CancellationToken, ValueTask<TResponse>> handler,
        CancellationToken cancellationToken)
    {
        using var linkedCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _shutdown.Token);

        var token = linkedCancellation.Token;

        _server.Start();

        try
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient client;

                try
                {
                    client = await _server.AcceptTcpClientAsync(token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    break;
                }
                catch (SocketException) when (token.IsCancellationRequested)
                {
                    break;
                }

                lock (_sessionsLock)
                {
                    var id = ++_nextSessionId;
                    _sessions[id] = HandleClientAsync(id, client, handler, token);
                }
            }
        }
        finally
        {
            _server.Stop();

            while (true)
            {
                Task[] sessions;

                lock (_sessionsLock)
                {
                    sessions = [.. _sessions.Values];
                }

                if (sessions.Length is 0)
                {
                    break;
                }

                await Task.WhenAll(sessions).ConfigureAwait(false);
            }
        }
    }

    private async Task HandleClientAsync<TRequest, TResponse>(
        int id,
        TcpClient client,
        Func<TRequest, CancellationToken, ValueTask<TResponse>> handler,
        CancellationToken cancellationToken)
    {
        using (client)
        {
            try
            {
                using var stream = client.GetStream();

                while (!cancellationToken.IsCancellationRequested)
                {
                    var request = await stream.ReadAsync<TRequest>(cancellationToken).ConfigureAwait(false);

                    try
                    {
                        var response = await handler(request, cancellationToken).ConfigureAwait(false);

                        await stream.WriteAsync(response, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        await stream.WriteAsync(new Exception($"{ex.GetType()}: {ex.Message}"), cancellationToken).ConfigureAwait(false);
                    }

                    await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Server shutting down.
            }
            catch (IOException)
            {
                // Client disconnected.
            }
            catch (SocketException)
            {
                // Connection terminated.
            }
            finally
            {
                lock (_sessionsLock)
                {
                    _sessions.Remove(id);
                }
            }
        }
    }

    public Task RunQueryServiceAsync<TResult>(
        Func<Expression, TResult> requestHandler,
        CancellationToken cancellationToken = default)
        => RunServiceAsync(requestHandler, cancellationToken);

    public Task RunAsyncQueryService<TResult>(
        Func<Expression, CancellationToken, ValueTask<TResult>> asyncRequestHandler,
        CancellationToken cancellationToken = default)
        => RunAsyncService(asyncRequestHandler, cancellationToken);

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _shutdown.Cancel();
        _server.Stop();
    }

    public async ValueTask DisposeAsync()
    {
        Dispose();

        if (_runTask is { } task)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // Expected during shutdown.
            }
        }

        _shutdown.Dispose();
    }
}

#if NET48

file static class Polyfill
{
    extension(ObjectDisposedException)
    {
        public static void ThrowIf(bool flag, object instance)
        {
            if (flag)
            {
                throw new ObjectDisposedException(instance.GetType().FullName);
            }
        }
    }

    extension(TcpListener listener)
    {
        public async Task<TcpClient> AcceptTcpClientAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var acceptTask = listener.AcceptTcpClientAsync();

            using (cancellationToken.Register(listener.Stop))
            {
                var completed = await Task.WhenAny(acceptTask, Task.Delay(Timeout.Infinite, cancellationToken)).ConfigureAwait(false);

                if (completed != acceptTask)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                }
            }

            return await acceptTask.ConfigureAwait(false);
        }
    }
}

#endif // NET48
