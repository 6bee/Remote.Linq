// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

ParseContextArgs(args);
Title("Simple Remote Query [Server]");
Demo.PrintDemoDescription();

PrintSetup("Starting WCF service...");
using var dataServiceHost = WcfHelper.CreateServiceHost<Server.TraditionalDataService>()
    .AddNetTcpEndpoint<Common.ServiceContract.ITraditionalDataService>("net.tcp://localhost:8080/traditionaldataservice")
    .OpenService();

using var remoteLinqDataServiceHost = WcfHelper.CreateServiceHost<Server.RemoteLinqDataService>()
    .AddNetTcpEndpoint<Common.ServiceContract.IRemoteLinqDataService>("net.tcp://localhost:8080/remotelinqdataservice")
    .OpenService();

PrintSetup("Starting client demo...");
new Demo().RunDemo();

PrintSetup();
PrintSetup("Done.");
WaitForEnterKey();
