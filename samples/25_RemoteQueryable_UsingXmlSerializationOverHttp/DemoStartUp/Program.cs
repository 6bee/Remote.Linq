// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using Server;
using static CommonHelper;

ParseContextArgs(args);
Title("Xml Serialization over Http");
const string host = "localhost";
const int port = 8089;

PrintSetup("Starting HTTP service...");
using var httpServer = new HttpServer(port);
httpServer.RunQueryService(new QueryService().ExecuteQueryAsync);

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
string url = $"http://{host}:{port}/queryservice/";
await new AsyncDemo(() => new RemoteRepository(url)).RunDemoAsync().ConfigureAwait(false);

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
