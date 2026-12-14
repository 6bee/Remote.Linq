// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

Title("protobuf-net Serialization over TCP/IP [Client]");
WaitForEnterKey("Launch the query service, then press <ENTER> to start the client.");

await new AsyncDemo(() => new RemoteRepository("localhost", 8899)).RunDemoAsync().ConfigureAwait(false);

WaitForEnterKey();
