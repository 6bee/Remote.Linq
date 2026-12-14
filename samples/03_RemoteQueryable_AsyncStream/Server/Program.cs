// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Server;
using static CommonHelper;

Title("Async Stream [Server]");
PrintNote("This demo uses a random delay on server side to simulate data item retrieval/generation via async stream.");
using var serviceHost = new TcpServer(8899);
serviceHost.RunAsyncStreamQueryService(new QueryService().ExecuteAsyncStreamQuery);

PrintServerReady();
WaitForEnterKey();
