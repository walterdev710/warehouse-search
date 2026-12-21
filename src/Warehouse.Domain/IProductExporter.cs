namespace Warehouse.Domain;

public interface IProductExporter
{
    // Returns the full path of the written file.
    string Export(string path, IReadOnlyList<Product> products);
}
