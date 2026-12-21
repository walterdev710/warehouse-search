using Warehouse.Domain;

namespace Warehouse.Services;

public class ProductService : IProductService
{
    private static readonly Dictionary<SortField, Comparison<Product>> Comparisons = new()
    {
        [SortField.Id] = (a, b) => a.Id.CompareTo(b.Id),
        [SortField.Name] = (a, b) => CompareText(a.Name, b.Name),
        [SortField.Category] = (a, b) => CompareText(a.Category, b.Category),
        [SortField.Price] = (a, b) => a.Price.CompareTo(b.Price),
        [SortField.Quantity] = (a, b) => a.Quantity.CompareTo(b.Quantity)
    };

    private readonly IReadOnlyList<Product> _products;
    private readonly IProductExporter _exporter;

    public ProductService(IProductRepository repository, IProductExporter exporter)
    {
        // The file is read once, when the program starts.
        var result = repository.Load();
        _products = result.Products;
        LoadErrors = result.Errors;
        _exporter = exporter;
    }

    public IReadOnlyList<LoadError> LoadErrors { get; }

    public IReadOnlyList<Product> GetSorted(SortField field, bool descending)
    {
        var comparer = Comparer<Product>.Create(Comparisons[field]);
        var ordered = descending
            ? _products.OrderByDescending(p => p, comparer)
            : _products.OrderBy(p => p, comparer);

        // Products with equal values stay in id order.
        return ordered.ThenBy(p => p.Id).ToList();
    }

    public IReadOnlyList<Product> Search(SearchCriteria criteria) =>
        _products.Where(p => Matches(p, criteria)).OrderBy(p => p.Id).ToList();

    public Product? FindById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public IReadOnlyList<Product> GetLowStock(int threshold) =>
        _products.Where(p => p.Quantity <= threshold).OrderBy(p => p.Quantity).ThenBy(p => p.Id).ToList();

    public string Export(string path, IReadOnlyList<Product> products) => _exporter.Export(path, products);

    private static bool Matches(Product product, SearchCriteria criteria) =>
        (criteria.Id is null || product.Id == criteria.Id) &&
        ContainsText(product.Name, criteria.Name) &&
        ContainsText(product.Category, criteria.Category) &&
        ContainsText(product.Material, criteria.Material) &&
        (criteria.Type is null || product.Type.Equals(criteria.Type, StringComparison.OrdinalIgnoreCase)) &&
        criteria.Price.Contains(product.Price) &&
        criteria.Quantity.Contains(product.Quantity);

    private static bool ContainsText(string value, string? part) =>
        part is null || value.Contains(part, StringComparison.OrdinalIgnoreCase);

    private static int CompareText(string a, string b) => string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
}
