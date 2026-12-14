// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using Server;
using static CommonHelper;

ParseContextArgs(args);
Title("Ix.NET");
PrintNote("This demo uses a random delay on server side to simulate data item retrieval/generation via async stream.");
const string host = "localhost";
const int port = 8899;

PrintSetup("Starting TCP service...");
using var asyncStreamServiceHost = new TcpStreamServer(port);
var asyncQueryService = new AsyncQueryService();
asyncStreamServiceHost.RunAsyncStreamQueryService(asyncQueryService.ExecuteAsyncStreamQuery, asyncQueryService.ExecuteQueryAsync);

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
await new AsyncStreamDemo(() => new AsyncTcpRemoteRepository(host, port)).RunDemoAsync().ConfigureAwait(false);

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
