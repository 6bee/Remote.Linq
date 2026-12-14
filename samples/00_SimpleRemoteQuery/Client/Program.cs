// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

using Client;
using static CommonHelper;

Title("Simple Remote Query [Client]");
Demo.PrintDemoDescription();
WaitForEnterKey("Launch the server and then press <ENTER> to run the queries.");

new Demo().RunDemo();

PrintSetup("Done");
WaitForEnterKey("Press <ENTER> to terminate the client.");
