// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Grpc.Core;
using Server;
using static CommonHelper;

Title("ServiceModel gRPC [Server]");

var server = new Grpc.Core.Server();
server.Ports.Add(new ServerPort("localhost", 8899, ServerCredentials.Insecure));

server.Services.AddServiceModelTransient(() => new QueryService());

server.Start();

PrintServerReady();
WaitForEnterKey();
