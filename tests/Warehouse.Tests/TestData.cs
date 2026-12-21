using Warehouse.Domain;

namespace Warehouse.Tests;

public static class TestData
{
    public static List<Product> Products() =>
    [
        new BedLinen(1, "Cotton Sheet", "Sheets", 18.50m, 40, "Cotton", "Double"),
        new BedLinen(2, "Silk Pillowcase", "Pillowcases", 12.00m, 4, "Silk", "50x70"),
        new Dish(3, "Dinner Plate Set", "Plates", 35.00m, 15, "Porcelain", 6),
        new Dish(4, "Glass Bowl", "Bowls", 7.25m, 0, "Glass", 1)
    ];

    public static string Ids(IEnumerable<Product> products) => string.Join(",", products.Select(p => p.Id));
}
