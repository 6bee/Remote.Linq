// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using Server;
using static CommonHelper;

ParseContextArgs(args);
Title("protobuf-net Serialization over TCP/IP");
const string host = "localhost";
const int port = 8899;

PrintSetup("Starting TCP service...");
await using var serviceHost = new TcpServer("0.0.0.0", port);
_ = serviceHost.RunAsyncQueryService(new QueryService().ExecuteQueryAsync);

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
await new AsyncDemo(() => new RemoteRepository(host, port)).RunDemoAsync().ConfigureAwait(false);

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
