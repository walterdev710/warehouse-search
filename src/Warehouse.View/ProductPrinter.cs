using System.Globalization;
using Warehouse.Domain;

namespace Warehouse.View;

public class ProductPrinter(TextWriter output)
{
    public void Table(IReadOnlyList<Product> products)
    {
        string[] header = ["ID", "Name", "Category", "Price", "Qty", "Material", "Size/Pieces"];
        List<string[]> rows = [header, .. products.Select(Row)];

        // Each column is as wide as its longest value.
        var widths = header.Select((_, column) => rows.Max(row => row[column].Length)).ToArray();

        foreach (var row in rows)
        {
            output.WriteLine(string.Join("  ", row.Select((value, column) => value.PadRight(widths[column]))).TrimEnd());
        }
    }

    public void Details(Product product)
    {
        output.WriteLine($"ID:       {product.Id}");
        output.WriteLine($"Name:     {product.Name}");
        output.WriteLine($"Type:     {product.Type}");
        output.WriteLine($"Category: {product.Category}");
        output.WriteLine($"Price:    {Money(product.Price)}");
        output.WriteLine($"Quantity: {product.Quantity}");
        output.WriteLine($"Material: {product.Material}");
        output.WriteLine($"{product.ExtraLabel + ":",-10}{product.ExtraValue}");
    }

    private static string[] Row(Product p) =>
    [
        p.Id.ToString(CultureInfo.InvariantCulture),
        p.Name,
        p.Category,
        Money(p.Price),
        p.Quantity.ToString(CultureInfo.InvariantCulture),
        p.Material,
        p.ExtraValue
    ];

    private static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
