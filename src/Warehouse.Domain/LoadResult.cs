namespace Warehouse.Domain;

public record LoadError(int LineNumber, string Reason);

public record LoadResult(IReadOnlyList<Product> Products, IReadOnlyList<LoadError> Errors);
