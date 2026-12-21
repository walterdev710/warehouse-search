using Warehouse.Controllers;

namespace Warehouse.View;

public class ConsoleApp
{
    private const string Help = """
        Commands:
          help                        show this list
          list [field] [asc|desc]     all products; field: id, name, category, price, quantity
          search key=value ...        keys: id, name, category, type, material,
                                      minprice, maxprice, minqty, maxqty
          details <id>                everything about one product
          low-stock [quantity]        products with this quantity or less (default 10)
          export <file>               save the last results to a new text file
          exit                        close the program
        Example: search type=linen material=cotton maxprice=40
        Use quotes for spaces: search category="duvet covers"
        """;

    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly IProductController _controller;
    private readonly ProductPrinter _printer;
    private readonly Dictionary<string, Func<IReadOnlyList<string>, CommandResult>> _commands;

    public ConsoleApp(TextReader input, TextWriter output, IProductController controller)
    {
        _input = input;
        _output = output;
        _controller = controller;
        _printer = new ProductPrinter(output);
        _commands = new(StringComparer.OrdinalIgnoreCase)
        {
            ["list"] = controller.List,
            ["search"] = controller.Search,
            ["details"] = controller.Details,
            ["low-stock"] = controller.LowStock,
            ["export"] = controller.Export
        };
    }

    public void Run()
    {
        ShowStartScreen();

        while (true)
        {
            _output.Write("\n> ");
            var line = _input.ReadLine();

            // ReadLine gives null when the input ends, for example after Ctrl+Z on Windows or Ctrl+D on Linux.
            if (line is null || !Handle(line))
            {
                break;
            }
        }

        _output.WriteLine("Goodbye!");
    }

    private void ShowStartScreen()
    {
        _output.WriteLine($"{AppInfo.Name}, version {AppInfo.Version}, created {AppInfo.Created}");
        _output.WriteLine($"Developer: {AppInfo.Developer} ({AppInfo.Email})");

        foreach (var error in _controller.LoadErrors)
        {
            _output.WriteLine($"Warning: line {error.LineNumber} of the inventory file was skipped: {error.Reason}");
        }

        _output.WriteLine();
        _output.WriteLine(Help);
    }

    // Returns false when the program should stop.
    private bool Handle(string line)
    {
        if (!InputTokenizer.TrySplit(line, out var words))
        {
            _output.WriteLine("A quote is not closed.");
            return true;
        }

        if (words.Count == 0)
        {
            _output.WriteLine("Type a command, or 'help' to see the list.");
            return true;
        }

        var name = words[0].ToLowerInvariant();
        if (name == "exit")
        {
            return false;
        }

        if (name == "help")
        {
            _output.WriteLine(Help);
        }
        else if (_commands.TryGetValue(name, out var command))
        {
            Print(name, command(words.Skip(1).ToList()));
        }
        else
        {
            _output.WriteLine($"Unknown command '{words[0]}'. Type 'help' to see the list.");
        }

        return true;
    }

    private void Print(string command, CommandResult result)
    {
        if (command == "details" && result.Products.Count == 1)
        {
            _printer.Details(result.Products[0]);
            return;
        }

        if (result.Products.Count > 0)
        {
            _printer.Table(result.Products);
        }

        _output.WriteLine(result.Message);
    }
}
