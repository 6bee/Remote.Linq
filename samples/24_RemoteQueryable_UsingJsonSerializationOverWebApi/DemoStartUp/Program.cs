// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

ParseContextArgs(args);
Title("JSON Serialization over Web API async");
const string host = "localhost";
const int port = 8089;

PrintSetup("Starting Web API service...");
using var webServer = new Server.WebApiServer(port);
webServer.Open();

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
await new AsyncDemo(() => new RemoteRepository(host, port)).RunDemoAsync().ConfigureAwait(false);

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
