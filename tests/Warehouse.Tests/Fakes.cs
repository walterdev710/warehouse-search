using Warehouse.Domain;

namespace Warehouse.Tests;

// In-memory stand-ins, so service and controller tests do not touch any file.
public class FakeRepository(IReadOnlyList<Product> products, params LoadError[] errors) : IProductRepository
{
    public LoadResult Load() => new(products, errors);
}

public class FakeExporter : IProductExporter
{
    public IReadOnlyList<Product> Exported { get; private set; } = [];
    public bool Fail { get; set; }

    public string Export(string path, IReadOnlyList<Product> products)
    {
        if (Fail)
        {
            throw new DataAccessException("disk is full");
        }

        Exported = products;
        return path;
    }
}
