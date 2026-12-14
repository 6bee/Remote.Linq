// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

ParseContextArgs(args);
Title("Async");
const string url = "net.pipe://localhost/8080/query";

PrintSetup("Starting WCF service...");
using var serviceHost = WcfHelper.CreateServiceHost<Server.QueryService>()
    .AddNetNamedPipeEndpoint<Common.ServiceContracts.IQueryService>(url)
    .OpenService();

PrintSetup("Starting client demo...");
PrintSetup("-------------------------------------------------");
await new AsyncDemo(() => new RemoteRepository(url)).RunDemoAsync().ConfigureAwait(false);

PrintSetup();
PrintSetup("-------------------------------------------------");
PrintSetup("Done.");
WaitForEnterKey();
