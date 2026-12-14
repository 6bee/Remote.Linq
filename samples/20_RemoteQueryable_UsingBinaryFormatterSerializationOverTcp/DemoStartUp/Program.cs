// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using static CommonHelper;

ParseContextArgs(args);
Title("Binary Serialization over TCP/IP");
const string host = "localhost";
const int port = 8899;

PrintSetup("Starting TCP service...");

await using var tcpServiceHost = new Server.TcpServer(port);
_ = tcpServiceHost.RunQueryServiceAsync(new Server.QueryService().ExecuteQuery);

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
new Client.Demo(() => new Client.RemoteRepository(host, port)).RunDemo();

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");

WaitForEnterKey();
