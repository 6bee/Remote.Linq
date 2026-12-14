// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using Grpc.Core;
using Server;
using static CommonHelper;

ParseContextArgs(args);
Title("ServiceModel gRPC");
const string host = "localhost";
const int port = 8899;

PrintSetup("Starting TCP service...");
var server = new Grpc.Core.Server();
server.Ports.Add(new ServerPort("localhost", 8899, ServerCredentials.Insecure));
server.Services.AddServiceModelTransient(() => new QueryService());
server.Start();

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
await new AsyncDemo(() => new RemoteRepository(host, port)).RunDemoAsync().ConfigureAwait(false);

await server.ShutdownAsync().ConfigureAwait(false);

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
