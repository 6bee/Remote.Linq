// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

Title("Async Stream [Client]");
PrintNote("This demo uses a random delay on server side to simulate data item retrieval/generation.");
WaitForEnterKey("Launch the query service, then press <ENTER> to start the client.");

await new AsyncStreamDemo(() => new AsyncRemoteStreamRepository("localhost", 8899)).RunDemoAsync().ConfigureAwait(false);

WaitForEnterKey();
