// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Common.ServiceContracts;
using Server;
using static CommonHelper;

Title("Dynamic Object with known types [Server]");
using var serviceHost = WcfHelper.CreateServiceHost<QueryService>()
    .AddNetNamedPipeEndpoint<IQueryService>("net.pipe://localhost/8080/query")
    .OpenService();

PrintServerReady();
WaitForEnterKey();
