using Warehouse.Domain;

namespace Warehouse.Tests;

public static class DomainTests
{
    public static void Run(TestRunner runner)
    {
        runner.Run("domain: product trims text fields", () =>
            Check.Equal("Cup", new Dish(1, "  Cup ", "Cups", 1m, 1, "Clay", 1).Name));

        runner.Run("domain: negative price is rejected", () =>
            Check.Throws<ArgumentException>(() => new Dish(1, "Cup", "Cups", -1m, 1, "Clay", 1)));

        runner.Run("domain: negative quantity is rejected", () =>
            Check.Throws<ArgumentException>(() => new Dish(1, "Cup", "Cups", 1m, -1, "Clay", 1)));

        runner.Run("domain: zero id is rejected", () =>
            Check.Throws<ArgumentException>(() => new Dish(0, "Cup", "Cups", 1m, 1, "Clay", 1)));

        runner.Run("domain: empty name is rejected", () =>
            Check.Throws<ArgumentException>(() => new BedLinen(1, " ", "Sheets", 1m, 1, "Linen", "Single")));

        runner.Run("domain: dish without pieces is rejected", () =>
            Check.Throws<ArgumentException>(() => new Dish(1, "Cup", "Cups", 1m, 1, "Clay", 0)));

        runner.Run("domain: range includes its bounds", () =>
        {
            var range = new ValueRange<int>(2, 5);
            Check.True(range.Contains(2) && range.Contains(5), "bounds should match");
            Check.True(!range.Contains(1) && !range.Contains(6), "outside values should not match");
        });

        runner.Run("domain: range knows when it is reversed", () =>
        {
            Check.True(new ValueRange<int>(5, 2).IsReversed, "5..2 is reversed");
            Check.True(!new ValueRange<int>(5).IsReversed, "open range is not reversed");
        });
    }
}
