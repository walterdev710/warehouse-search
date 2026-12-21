using System.Globalization;
using Warehouse.Domain;

namespace Warehouse.DataAccess;

// One product per line: type;id;name;category;price;quantity;material;size or pieces
public static class ProductLineFormat
{
    private const char Separator = ';';
    private const int FieldCount = 8;

    public static Product Parse(string line)
    {
        var fields = line.Split(Separator, StringSplitOptions.TrimEntries);
        if (fields.Length != FieldCount)
        {
            throw new FormatException($"expected {FieldCount} fields but found {fields.Length}");
        }

        var id = ParseWholeNumber(fields[1], "id");
        var price = ParsePrice(fields[4]);
        var quantity = ParseWholeNumber(fields[5], "quantity");

        return fields[0].ToLowerInvariant() switch
        {
            BedLinen.TypeName => new BedLinen(id, fields[2], fields[3], price, quantity, fields[6], fields[7]),
            Dish.TypeName => new Dish(id, fields[2], fields[3], price, quantity, fields[6], ParseWholeNumber(fields[7], "pieces")),
            _ => throw new FormatException($"unknown product type '{fields[0]}'")
        };
    }

    public static string Format(Product product) => string.Join(
        Separator,
        product.Type,
        product.Id.ToString(CultureInfo.InvariantCulture),
        product.Name,
        product.Category,
        product.Price.ToString("0.00", CultureInfo.InvariantCulture),
        product.Quantity.ToString(CultureInfo.InvariantCulture),
        product.Material,
        product.ExtraValue);

    private static int ParseWholeNumber(string text, string field) =>
        int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new FormatException($"{field} '{text}' is not a whole number");

    private static decimal ParsePrice(string text) =>
        decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new FormatException($"price '{text}' is not a number");
}
