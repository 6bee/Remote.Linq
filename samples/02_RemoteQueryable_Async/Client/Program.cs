// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

Title("Async [Client]");
WaitForEnterKey("Launch the query service, then press <ENTER> to start the client.");

await new AsyncDemo(() => new RemoteRepository("net.pipe://localhost/8080/query")).RunDemoAsync().ConfigureAwait(false);

WaitForEnterKey();
