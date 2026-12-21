using Warehouse.Controllers;
using Warehouse.DataAccess;
using Warehouse.Services;
using Warehouse.View;

namespace Warehouse.Tests;

// Uses the real classes of every layer together, with a small file made by the test.
public static class IntegrationTests
{
    public static void Run(TestRunner runner)
    {
        runner.Run("integration: load, search and export through all layers", () =>
        {
            using var folder = new TempFolder();
            var inventory = folder.Write(
                "inventory.txt",
                "linen;1;Cotton Sheet;Sheets;18.50;40;Cotton;Double",
                "broken line",
                "dish;2;Dinner Plate Set;Plates;35;15;Porcelain;6");
            var export = folder.PathTo("result file.txt");

            var service = new ProductService(new FileProductRepository(inventory), new FileProductExporter());
            var output = new StringWriter();
            var input = new StringReader($"search name=\"plate set\"\nexport \"{export}\"\nexit");
            new ConsoleApp(input, output, new ProductController(service)).Run();

            Check.Contains("line 2 of the inventory file was skipped", output.ToString());
            Check.Contains("Saved 1 product(s)", output.ToString());
            Check.Equal("dish;2;Dinner Plate Set;Plates;35.00;15;Porcelain;6", File.ReadAllText(export).Trim());
        });
    }
}
