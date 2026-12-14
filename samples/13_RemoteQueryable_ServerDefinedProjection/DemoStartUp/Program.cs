// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

ParseContextArgs(args);
Title("Server Defined Projection");
const string url = "net.pipe://localhost/8080/query";

PrintSetup("Starting WCF service...");
using var serviceHost = WcfHelper.CreateServiceHost<Server.QueryService>()
    .AddNetNamedPipeEndpoint<Common.ServiceContracts.IQueryService>(url)
    .OpenService();

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
new Demo(() => new RemoteRepository(url, accessToken: "secure1234")).RunDemo();

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
