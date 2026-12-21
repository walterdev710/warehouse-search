using Warehouse.Controllers;
using Warehouse.DataAccess;
using Warehouse.Domain;
using Warehouse.Services;
using Warehouse.View;

// A different inventory file can be passed as the first argument.
var path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "data", "inventory.txt");

// This is the only place that knows which classes implement the interfaces.
try
{
    var service = new ProductService(new FileProductRepository(path), new FileProductExporter());
    var app = new ConsoleApp(Console.In, Console.Out, new ProductController(service));
    app.Run();
    return 0;
}
catch (DataAccessException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
