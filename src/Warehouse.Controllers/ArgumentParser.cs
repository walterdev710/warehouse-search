using System.Globalization;
using Warehouse.Domain;

namespace Warehouse.Controllers;

// Turns "key=value" words typed by the user into search criteria.
internal static class ArgumentParser
{
    public const string SearchKeys = "id, name, category, type, material, minprice, maxprice, minqty, maxqty";

    public static bool TryParseCriteria(IReadOnlyList<string> args, out SearchCriteria criteria, out string error)
    {
        criteria = new SearchCriteria();
        error = string.Empty;
        var usedKeys = new HashSet<string>();

        foreach (var arg in args)
        {
            var parts = arg.Split('=', 2);
            var key = parts[0].ToLowerInvariant();
            var value = parts.Length == 2 ? parts[1].Trim() : string.Empty;

            if (value.Length == 0)
            {
                error = $"'{arg}' is not in the form key=value";
            }
            else if (!usedKeys.Add(key))
            {
                error = $"'{key}' is given twice";
            }
            else
            {
                criteria = Apply(criteria, key, value, out error);
            }

            if (error.Length > 0)
            {
                return false;
            }
        }

        if (criteria.Price.IsReversed || criteria.Quantity.IsReversed)
        {
            error = "the minimum cannot be bigger than the maximum";
            return false;
        }

        return true;
    }

    public static bool TryParseNumber(string text, out int number) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number);

    private static bool TryParsePrice(string text, out decimal price) =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price);

    private static SearchCriteria Apply(SearchCriteria criteria, string key, string value, out string error)
    {
        error = string.Empty;
        switch (key)
        {
            case "name":
                return criteria with { Name = value };
            case "category":
                return criteria with { Category = value };
            case "material":
                return criteria with { Material = value };
            case "type" when value.ToLowerInvariant() is BedLinen.TypeName or Dish.TypeName:
                return criteria with { Type = value };
            case "type":
                error = $"type must be '{BedLinen.TypeName}' or '{Dish.TypeName}'";
                break;
            case "id" when TryParseNumber(value, out var id):
                return criteria with { Id = id };
            case "minqty" when TryParseNumber(value, out var min):
                return criteria with { Quantity = criteria.Quantity with { Min = min } };
            case "maxqty" when TryParseNumber(value, out var max):
                return criteria with { Quantity = criteria.Quantity with { Max = max } };
            case "minprice" when TryParsePrice(value, out var min):
                return criteria with { Price = criteria.Price with { Min = min } };
            case "maxprice" when TryParsePrice(value, out var max):
                return criteria with { Price = criteria.Price with { Max = max } };
            case "id" or "minqty" or "maxqty" or "minprice" or "maxprice":
                error = $"'{value}' is not a valid number for {key}";
                break;
            default:
                error = $"unknown search key '{key}'. Use: {SearchKeys}";
                break;
        }

        return criteria;
    }
}
