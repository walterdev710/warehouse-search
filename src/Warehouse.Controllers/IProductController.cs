using Warehouse.Domain;

namespace Warehouse.Controllers;

public interface IProductController
{
    IReadOnlyList<LoadError> LoadErrors { get; }

    CommandResult List(IReadOnlyList<string> args);

    CommandResult Search(IReadOnlyList<string> args);

    CommandResult Details(IReadOnlyList<string> args);

    CommandResult LowStock(IReadOnlyList<string> args);

    CommandResult Export(IReadOnlyList<string> args);
}
