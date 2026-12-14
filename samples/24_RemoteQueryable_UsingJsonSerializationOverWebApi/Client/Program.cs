// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

Title("JSON Serialization over Web API async [Client]");
WaitForEnterKey("Launch the query service, then press <ENTER> to start the client.");

await new AsyncDemo(() => new RemoteRepository("localhost", 8089)).RunDemoAsync().ConfigureAwait(false);

WaitForEnterKey();
