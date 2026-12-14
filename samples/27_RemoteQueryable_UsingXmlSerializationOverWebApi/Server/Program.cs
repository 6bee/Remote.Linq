// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Server;
using static CommonHelper;

Title("Xml Serialization over Web API [Server]");
using var server = new WebApiServer(8089);
server.Open();

PrintSetup("The query service is ready.");
WaitForEnterKey();
