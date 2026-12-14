// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using Server;
using static CommonHelper;

ParseContextArgs(args);
Title("Async Stream");
PrintNote("This demo uses a random delay on server side to simulate data item retrieval/generation via async stream.");
const string host = "localhost";
const int port = 8899;

PrintSetup("Starting TCP service...");
using var serviceHost = new TcpServer(port);
serviceHost.RunAsyncStreamQueryService(new QueryService().ExecuteAsyncStreamQuery);

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
await new AsyncStreamDemo(() => new AsyncRemoteStreamRepository(host, port)).RunDemoAsync().ConfigureAwait(false);

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
