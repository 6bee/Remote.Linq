// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Server;
using static CommonHelper;

Title("MessagePack Serialization over TCP/IP [Server]");
await using var serviceHost = new TcpServer(8899);
await serviceHost.RunAsyncQueryService(new QueryService().ExecuteQueryAsync);

PrintServerReady();
WaitForEnterKey();
