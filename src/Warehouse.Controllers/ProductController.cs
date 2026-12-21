using Warehouse.Domain;
using Warehouse.Services;

namespace Warehouse.Controllers;

public class ProductController : IProductController
{
    private const int DefaultLowStock = 10;

    // Enum.TryParse would also accept numbers, so only these names are allowed.
    private static readonly Dictionary<string, SortField> SortFields =
        Enum.GetValues<SortField>().ToDictionary(f => f.ToString(), StringComparer.OrdinalIgnoreCase);

    private readonly IProductService _service;

    // The products shown by the last command, which is what "export" writes.
    private IReadOnlyList<Product> _lastShown = [];

    public ProductController(IProductService service)
    {
        _service = service;
    }

    public IReadOnlyList<LoadError> LoadErrors => _service.LoadErrors;

    public CommandResult List(IReadOnlyList<string> args)
    {
        const string usage = "Usage: list [id|name|category|price|quantity] [asc|desc]";
        var field = SortField.Id;
        var order = args.Count > 1 ? args[1].ToLowerInvariant() : "asc";

        if (args.Count > 0 && !SortFields.TryGetValue(args[0], out field))
        {
            return CommandResult.Error($"Unknown sort field '{args[0]}'. {usage}");
        }

        if (args.Count > 2 || order is not ("asc" or "desc"))
        {
            return CommandResult.Error(usage);
        }

        return Show(_service.GetSorted(field, order == "desc"));
    }

    public CommandResult Search(IReadOnlyList<string> args)
    {
        if (args.Count == 0)
        {
            return CommandResult.Error($"Usage: search key=value ... Keys: {ArgumentParser.SearchKeys}");
        }

        return ArgumentParser.TryParseCriteria(args, out var criteria, out var error)
            ? Show(_service.Search(criteria))
            : CommandResult.Error($"Search failed: {error}");
    }

    public CommandResult Details(IReadOnlyList<string> args)
    {
        if (args.Count != 1 || !ArgumentParser.TryParseNumber(args[0], out var id))
        {
            return CommandResult.Error("Usage: details <id>, where id is a number");
        }

        var product = _service.FindById(id);
        return Show(product is null ? [] : [product]);
    }

    public CommandResult LowStock(IReadOnlyList<string> args)
    {
        var threshold = DefaultLowStock;
        if (args.Count > 1 || (args.Count == 1 && !ArgumentParser.TryParseNumber(args[0], out threshold)))
        {
            return CommandResult.Error("Usage: low-stock [quantity], where quantity is a number");
        }

        return Show(_service.GetLowStock(threshold));
    }

    public CommandResult Export(IReadOnlyList<string> args)
    {
        if (args.Count != 1 || string.IsNullOrWhiteSpace(args[0]))
        {
            return CommandResult.Error("Usage: export <file>. Put quotes around a name with spaces.");
        }

        if (_lastShown.Count == 0)
        {
            return CommandResult.Error("Nothing to export. Run list, search or low-stock first.");
        }

        try
        {
            var path = _service.Export(args[0], _lastShown);
            return CommandResult.Ok($"Saved {_lastShown.Count} product(s) to {path}");
        }
        catch (DataAccessException ex)
        {
            return CommandResult.Error(ex.Message);
        }
    }

    private CommandResult Show(IReadOnlyList<Product> products)
    {
        _lastShown = products;
        return CommandResult.Ok(products.Count == 0 ? "No products found." : $"Found {products.Count} product(s).", products);
    }
}
