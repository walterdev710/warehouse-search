using System.Globalization;
using Warehouse.DataAccess;
using Warehouse.Domain;

namespace Warehouse.Tests;

public static class DataAccessTests
{
    public static void Run(TestRunner runner)
    {
        runner.Run("data: reads both product types and skips comments", () =>
        {
            using var folder = new TempFolder();
            var path = folder.Write(
                "items.txt",
                "# header",
                "",
                "linen;1;Sheet;Sheets;10.50;3;Cotton;Double",
                "dish;2;Plate;Plates;4;7;Ceramic;6");

            var result = new FileProductRepository(path).Load();

            Check.Equal(0, result.Errors.Count);
            Check.Equal(10.50m, result.Products[0].Price);
            Check.Equal("6", result.Products[1].ExtraValue);
        });

        runner.Run("data: bad lines are reported with line numbers", () =>
        {
            using var folder = new TempFolder();
            var path = folder.Write(
                "items.txt",
                "linen;1;Sheet;Sheets;10;3;Cotton;Double",
                "linen;2;Sheet;Sheets;abc;3;Cotton;Double",
                "linen;3;Sheet;Sheets;1,5;3;Cotton;Double",
                "dish;4;Plate;Plates;4;-1;Ceramic;6",
                "sofa;5;Sofa;Furniture;4;1;Wood;1",
                "dish;1;Plate;Plates;4;1;Ceramic;6",
                "dish;6;Plate");

            var result = new FileProductRepository(path).Load();

            Check.Equal(1, result.Products.Count);
            Check.Equal("2,3,4,5,6,7", string.Join(",", result.Errors.Select(e => e.LineNumber)));
        });

        runner.Run("data: empty file gives no products", () =>
        {
            using var folder = new TempFolder();
            var result = new FileProductRepository(folder.Write("empty.txt")).Load();
            Check.Equal(0, result.Products.Count);
        });

        runner.Run("data: missing file gives a clear error", () =>
        {
            using var folder = new TempFolder();
            var repository = new FileProductRepository(folder.PathTo("nothing.txt"));
            Check.Throws<DataAccessException>(() => repository.Load());
        });

        runner.Run("data: exported file can be loaded again", () =>
        {
            using var folder = new TempFolder();
            var path = folder.PathTo("out.txt");

            new FileProductExporter().Export(path, TestData.Products());
            var result = new FileProductRepository(path).Load();

            Check.Equal(0, result.Errors.Count);
            Check.Equal("1,2,3,4", TestData.Ids(result.Products));
        });

        runner.Run("data: export does not overwrite a file", () =>
        {
            using var folder = new TempFolder();
            var path = folder.Write("keep.txt", "keep me");

            Check.Throws<DataAccessException>(() => new FileProductExporter().Export(path, TestData.Products()));
            Check.Equal("keep me", File.ReadAllText(path).Trim());
        });

        runner.Run("data: export to a missing folder gives a clear error", () =>
        {
            using var folder = new TempFolder();
            var path = folder.PathTo(Path.Combine("no-such-folder", "out.txt"));
            Check.Throws<DataAccessException>(() => new FileProductExporter().Export(path, TestData.Products()));
        });

        runner.Run("data: prices use a dot under any system culture", () =>
        {
            var previous = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
            try
            {
                var product = ProductLineFormat.Parse("dish;1;Cup;Cups;4.50;1;Clay;1");
                Check.Equal(4.50m, product.Price);
                Check.Contains(";4.50;", ProductLineFormat.Format(product));
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        });
    }
}
