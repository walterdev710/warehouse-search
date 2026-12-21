using Warehouse.Domain;

namespace Warehouse.Controllers;

public record CommandResult(bool Success, string Message, IReadOnlyList<Product> Products)
{
    public static CommandResult Ok(string message, IReadOnlyList<Product>? products = null) =>
        new(true, message, products ?? []);

    public static CommandResult Error(string message) => new(false, message, []);
}
