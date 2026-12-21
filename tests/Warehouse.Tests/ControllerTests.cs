using Warehouse.Controllers;
using Warehouse.Services;

namespace Warehouse.Tests;

public static class ControllerTests
{
    private static ProductController Create(FakeExporter? exporter = null) =>
        new(new ProductService(new FakeRepository(TestData.Products()), exporter ?? new FakeExporter()));

    public static void Run(TestRunner runner)
    {
        runner.Run("controller: list without arguments sorts by id", () =>
            Check.Equal("1,2,3,4", TestData.Ids(Create().List([]).Products)));

        runner.Run("controller: list accepts field and order in any case", () =>
            Check.Equal("1,3,2,4", TestData.Ids(Create().List(["Quantity", "DESC"]).Products)));

        runner.Run("controller: list rejects bad arguments", () =>
        {
            var controller = Create();
            Check.True(!controller.List(["colour"]).Success, "unknown field");
            Check.True(!controller.List(["3"]).Success, "number as field");
            Check.True(!controller.List(["name", "up"]).Success, "unknown order");
            Check.True(!controller.List(["name", "asc", "x"]).Success, "too many words");
        });

        runner.Run("controller: search reads several filters", () =>
        {
            var result = Create().Search(["type=linen", "minprice=15", "maxqty=50"]);
            Check.Equal("1", TestData.Ids(result.Products));
        });

        runner.Run("controller: search with no match says so", () =>
            Check.Equal("No products found.", Create().Search(["name=sofa"]).Message));

        runner.Run("controller: search rejects bad input", () =>
        {
            string[][] inputs =
            [
                [],
                ["cotton"],
                ["name="],
                ["colour=red"],
                ["type=sofa"],
                ["id=abc"],
                ["minprice=1,5"],
                ["maxqty=-1"],
                ["maxqty=99999999999"],
                ["minprice=10", "maxprice=5"],
                ["name=a", "NAME=b"]
            ];

            var controller = Create();
            foreach (var input in inputs)
            {
                Check.True(!controller.Search(input).Success, $"accepted: {string.Join(" ", input)}");
            }
        });

        runner.Run("controller: details needs one numeric id", () =>
        {
            var controller = Create();
            Check.Equal("3", TestData.Ids(controller.Details(["3"]).Products));
            Check.Equal("No products found.", controller.Details(["99"]).Message);
            Check.True(!controller.Details(["abc"]).Success, "text id");
            Check.True(!controller.Details([]).Success, "missing id");
        });

        runner.Run("controller: low stock uses 10 by default", () =>
        {
            Check.Equal("4,2", TestData.Ids(Create().LowStock([]).Products));
            Check.Equal("4", TestData.Ids(Create().LowStock(["0"]).Products));
            Check.True(!Create().LowStock(["few"]).Success, "text threshold");
        });

        runner.Run("controller: export writes the last results", () =>
        {
            var exporter = new FakeExporter();
            var controller = Create(exporter);
            controller.Search(["type=dish"]);

            Check.True(controller.Export(["out.txt"]).Success, "export failed");
            Check.Equal("3,4", TestData.Ids(exporter.Exported));
        });

        runner.Run("controller: export without results is refused", () =>
        {
            var controller = Create();
            Check.True(!controller.Export(["out.txt"]).Success, "nothing was shown yet");
            controller.List([]);
            Check.True(!controller.Export([""]).Success, "empty file name");

            controller.Search(["name=sofa"]);
            Check.True(!controller.Export(["out.txt"]).Success, "last search was empty");
        });

        runner.Run("controller: export error becomes a message", () =>
        {
            var controller = Create(new FakeExporter { Fail = true });
            controller.List([]);
            Check.Equal("disk is full", controller.Export(["out.txt"]).Message);
        });
    }
}
