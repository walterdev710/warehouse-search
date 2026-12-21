namespace Warehouse.Domain;

public abstract class Product
{
    protected Product(int id, string name, string category, decimal price, int quantity, string material)
    {
        if (id <= 0)
        {
            throw new ArgumentException("id must be a positive number");
        }

        if (price < 0)
        {
            throw new ArgumentException("price cannot be negative");
        }

        if (quantity < 0)
        {
            throw new ArgumentException("quantity cannot be negative");
        }

        Id = id;
        Name = Required(name, "name");
        Category = Required(category, "category");
        Price = price;
        Quantity = quantity;
        Material = Required(material, "material");
    }

    public int Id { get; }
    public string Name { get; }
    public string Category { get; }
    public decimal Price { get; }
    public int Quantity { get; }
    public string Material { get; }

    public abstract string Type { get; }

    // The field that only this kind of product has, for example size or number of pieces.
    public abstract string ExtraLabel { get; }
    public abstract string ExtraValue { get; }

    protected static string Required(string value, string field) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException($"{field} is empty") : value.Trim();
}
