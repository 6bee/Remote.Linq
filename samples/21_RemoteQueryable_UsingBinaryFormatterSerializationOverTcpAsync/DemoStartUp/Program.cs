// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

ParseContextArgs(args);
Title("Binary Serialization over TCP/IP async");
const string host = "localhost";
const int port = 8899;

PrintSetup("Starting TCP service...");
await using var serviceHost = new Server.TcpServer(port);
_ = serviceHost.RunAsyncQueryService(new Server.QueryService().ExecuteQueryAsync);

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
await new AsyncDemo(() => new RemoteRepository(host, port)).RunDemoAsync().ConfigureAwait(false);

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
