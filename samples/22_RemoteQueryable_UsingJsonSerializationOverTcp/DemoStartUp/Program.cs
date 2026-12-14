// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

ParseContextArgs(args);
Title("JSON Serialization over TCP/IP");
const string host = "localhost";
const int port = 8899;

PrintSetup("Starting TCP service...");
await using var serviceHost = new Server.TcpServer(port);
_ = serviceHost.RunQueryServiceAsync(new Server.QueryService().ExecuteQuery);

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
new Demo(() => new RemoteRepository(host, port)).RunDemo();

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
