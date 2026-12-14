// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Server;
using static CommonHelper;

Title("Binary Serialization over TCP/IP [Server]");
await using var serviceHost = new TcpServer("127.0.0.1", 8899);
await serviceHost.RunQueryServiceAsync(new QueryService().ExecuteQuery).ConfigureAwait(false);

PrintServerReady();
WaitForEnterKey();
