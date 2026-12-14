// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using Server;
using static CommonHelper;

ParseContextArgs(args);
Title("Entity Framework Core");
const int port = 8899;

PrintSetup("Starting TCP service...");
await using var serviceHost = new TcpServer(port);
_ = serviceHost.RunAsyncQueryService(new QueryService().ExecuteQueryAsync);

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
await new Demo(() => new RemoteRepository("localhost", port)).RunDemoAsync().ConfigureAwait(false);

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
