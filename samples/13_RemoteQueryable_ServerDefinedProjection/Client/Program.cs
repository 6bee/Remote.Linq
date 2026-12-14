// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

Title("Server Defined Projection [Client]");
WaitForEnterKey("Launch the query service, then press <ENTER> to start the client.");

new Demo(() => new RemoteRepository("net.pipe://localhost/8080/query", accessToken: "secure1234")).RunDemo();

WaitForEnterKey();
