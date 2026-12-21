namespace Warehouse.Domain;

public record SearchCriteria
{
    public int? Id { get; init; }
    public string? Name { get; init; }
    public string? Category { get; init; }
    public string? Type { get; init; }
    public string? Material { get; init; }
    public ValueRange<decimal> Price { get; init; } = new();
    public ValueRange<int> Quantity { get; init; } = new();
}
