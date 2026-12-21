using Warehouse.Tests;

var runner = new TestRunner();

DomainTests.Run(runner);
DataAccessTests.Run(runner);
ServiceTests.Run(runner);
ControllerTests.Run(runner);
ViewTests.Run(runner);
IntegrationTests.Run(runner);
return runner.Summary();
