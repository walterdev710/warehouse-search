using Warehouse.Domain;
using Warehouse.Services;

namespace Warehouse.Tests;

public static class ServiceTests
{
    public static void Run(TestRunner runner)
    {
        var service = new ProductService(new FakeRepository(TestData.Products()), new FakeExporter());

        runner.Run("service: sort by price ascending", () =>
            Check.Equal("4,2,1,3", TestData.Ids(service.GetSorted(SortField.Price, descending: false))));

        runner.Run("service: sort by name descending", () =>
            Check.Equal("2,4,3,1", TestData.Ids(service.GetSorted(SortField.Name, descending: true))));

        runner.Run("service: search by part of the name ignores case", () =>
            Check.Equal("1", TestData.Ids(service.Search(new SearchCriteria { Name = "SHEET" }))));

        runner.Run("service: search combines filters", () =>
        {
            var criteria = new SearchCriteria
            {
                Type = "dish",
                Price = new ValueRange<decimal>(Max: 40m),
                Quantity = new ValueRange<int>(Min: 1)
            };

            Check.Equal("3", TestData.Ids(service.Search(criteria)));
        });

        runner.Run("service: search with no match is empty", () =>
            Check.Equal(0, service.Search(new SearchCriteria { Material = "wood" }).Count));

        runner.Run("service: find by id", () =>
        {
            Check.Equal("Glass Bowl", service.FindById(4)?.Name);
            Check.True(service.FindById(99) is null, "id 99 should not exist");
        });

        runner.Run("service: low stock includes the threshold, lowest first", () =>
            Check.Equal("4,2", TestData.Ids(service.GetLowStock(4))));
    }
}
