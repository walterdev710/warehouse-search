using Warehouse.Tests;

var runner = new TestRunner();

DomainTests.Run(runner);
return runner.Summary();
