using Warehouse.Controllers;
using Warehouse.Services;
using Warehouse.View;

namespace Warehouse.Tests;

public static class ViewTests
{
    private static string RunApp(params string[] commands)
    {
        var controller = new ProductController(
            new ProductService(new FakeRepository(TestData.Products()), new FakeExporter()));
        var output = new StringWriter();

        new ConsoleApp(new StringReader(string.Join('\n', commands)), output, controller).Run();
        return output.ToString();
    }

    public static void Run(TestRunner runner)
    {
        runner.Run("view: quoted text stays one word", () =>
        {
            Check.True(InputTokenizer.TrySplit("  search   name=\"silk pillow\" ", out var words), "split failed");
            Check.Equal("search|name=silk pillow", string.Join('|', words));
        });

        runner.Run("view: open quote is reported", () =>
            Check.Contains("A quote is not closed.", RunApp("search name=\"silk")));

        runner.Run("view: start screen shows app and developer", () =>
        {
            var output = RunApp("exit");
            Check.Contains("Bed Linens and Dishes Warehouse, version 1.0.0, created 2026-12-21", output);
            Check.Contains("Abdullabek_Adilov@student.itpu.uz", output);
            Check.Contains("low-stock", output);
        });

        runner.Run("view: details shows one product", () =>
        {
            var output = RunApp("details 3");
            Check.Contains("Pieces:   6", output);
            Check.Contains("Price:    35.00", output);
        });

        runner.Run("view: unknown and empty commands keep the program running", () =>
        {
            var output = RunApp("", "dance", "details 1", "exit");
            Check.Contains("Type a command", output);
            Check.Contains("Unknown command 'dance'", output);
            Check.Contains("Cotton Sheet", output);
        });

        runner.Run("view: nothing is run after exit", () =>
            Check.True(!RunApp("exit", "details 1").Contains("Cotton Sheet"), "command ran after exit"));

        runner.Run("view: end of input closes the program", () =>
            Check.Contains("Goodbye!", RunApp()));
    }
}
