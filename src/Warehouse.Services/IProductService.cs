using Warehouse.Domain;

namespace Warehouse.Services;

public interface IProductService
{
    IReadOnlyList<LoadError> LoadErrors { get; }

    IReadOnlyList<Product> GetSorted(SortField field, bool descending);

    IReadOnlyList<Product> Search(SearchCriteria criteria);

    Product? FindById(int id);

    IReadOnlyList<Product> GetLowStock(int threshold);

    string Export(string path, IReadOnlyList<Product> products);
}
