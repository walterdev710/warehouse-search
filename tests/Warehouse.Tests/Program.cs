using Warehouse.Tests;

var runner = new TestRunner();

DomainTests.Run(runner);
DataAccessTests.Run(runner);
ServiceTests.Run(runner);
return runner.Summary();
