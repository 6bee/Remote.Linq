// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

#pragma warning disable IDE0161 // Convert to file-scoped namespace
using System.Runtime.CompilerServices;

namespace Client
#pragma warning restore IDE0161 // Convert to file-scoped namespace
{
    public interface IAsyncDemo
    {
        Task RunAsync();
    }
}

public static class IAsyncDemoExtensions
{
    /// <summary>
    /// Run demo and print any unexpected exception to console.
    /// </summary>
    public static void RunAsyncDemo(this Client.IAsyncDemo demo)
    {
        try
        {
            demo.RunAsync().Wait();
        }
        catch (Exception ex)
        {
            CommonHelper.PrintError(ex);
            CommonHelper.Print("hit enter to continue");
            Console.ReadLine();
        }
    }

    /// <summary>
    /// Run demo and print any unexpected exception to console.
    /// </summary>
    public static async Task RunDemoAsync(this Client.IAsyncDemo demo)
    {
        try
        {
            await demo.RunAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            CommonHelper.PrintError(ex);
            CommonHelper.Print("hit enter to continue");
            Console.ReadLine();
        }
    }
}
