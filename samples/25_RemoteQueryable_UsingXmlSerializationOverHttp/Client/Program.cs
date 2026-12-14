// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

Title("Xml Serialization over Http [Client]");
WaitForEnterKey("Launch the query service, then press <ENTER> to start the client.");

await new AsyncDemo(() => new RemoteRepository("http://localhost:8089/queryservice")).RunDemoAsync().ConfigureAwait(false);

WaitForEnterKey();
