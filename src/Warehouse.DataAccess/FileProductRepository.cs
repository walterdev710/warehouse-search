using Warehouse.Domain;

namespace Warehouse.DataAccess;

public class FileProductRepository : IProductRepository
{
    private readonly string _path;

    public FileProductRepository(string path)
    {
        _path = path;
    }

    public LoadResult Load()
    {
        var products = new List<Product>();
        var errors = new List<LoadError>();
        var usedIds = new HashSet<int>();
        var lineNumber = 0;

        foreach (var line in ReadLines())
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
            {
                continue;
            }

            // A bad line is recorded and skipped so the rest of the file still loads.
            try
            {
                var product = ProductLineFormat.Parse(line);
                if (usedIds.Add(product.Id))
                {
                    products.Add(product);
                }
                else
                {
                    errors.Add(new LoadError(lineNumber, $"id {product.Id} is already used"));
                }
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException)
            {
                errors.Add(new LoadError(lineNumber, ex.Message));
            }
        }

        return new LoadResult(products, errors);
    }

    private string[] ReadLines()
    {
        try
        {
            return File.ReadAllLines(_path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            throw new DataAccessException($"Cannot read inventory file '{_path}': {ex.Message}", ex);
        }
    }
}
