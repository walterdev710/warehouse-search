# Bed Linens and Dishes Warehouse

A C# console program for searching the stock of a warehouse that keeps bed linen and dishes. It reads the inventory from a text file when it starts and then waits for commands.

Developer: Abdullabek (Abdullabek_Adilov@student.itpu.uz)

## What you need

The .NET 10 SDK. The project uses no NuGet packages.

## Build, run and test

Run these from the repository folder.

```
dotnet build
dotnet run --project src/Warehouse.View
dotnet run --project tests/Warehouse.Tests
```

The tests are an ordinary console program with a small test runner of its own. It prints one line for each test and returns exit code 1 if any test fails.

To load another inventory file, pass its path after `--`. The sample below has wrong lines in it, so you can see how they are reported:

```
dotnet run --project src/Warehouse.View -- samples/broken_inventory.txt
```

## Commands

| Command | What it does |
| --- | --- |
| `help` | shows the list of commands |
| `list [field] [asc\|desc]` | all products, sorted by `id`, `name`, `category`, `price` or `quantity` |
| `search key=value ...` | products that match every filter |
| `details <id>` | all fields of one product |
| `low-stock [quantity]` | products with this quantity or less, 10 if you give no number |
| `export <file>` | saves the last results to a new text file |
| `exit` | closes the program |

Search keys are `id`, `name`, `category`, `type` (`linen` or `dish`), `material`, `minprice`, `maxprice`, `minqty` and `maxqty`. `name`, `category` and `material` also match a part of the word, and letter case does not matter. Prices are written with a dot.

```
list price desc
search type=linen material=cotton maxprice=40
search category="duvet covers" minqty=1
details 201
low-stock 5
export results.txt
```

`export` will not overwrite a file that already exists.

## Inventory file

The default file is `data/inventory.txt`. It is copied next to the program during the build, so build again after you edit it. Each product is one line with eight fields separated by `;`:

```
type;id;name;category;price;quantity;material;size or pieces
linen;102;Classic Cotton Sheet;Sheets;24.00;85;Cotton;Double
dish;201;White Dinner Plate Set;Plates;34.00;56;Porcelain;6
```

Empty lines and lines starting with `#` are ignored. A line that cannot be read is skipped, and the program prints its number and the reason at startup.

## Project layout

| Project | Contents |
| --- | --- |
| `src/Warehouse.Domain` | product classes, search criteria, interfaces for reading and writing files |
| `src/Warehouse.DataAccess` | reading the inventory file and writing exports |
| `src/Warehouse.Services` | sorting, searching, low stock |
| `src/Warehouse.Controllers` | checks what the user typed and calls the service |
| `src/Warehouse.View` | the console: menu, input, output, program start |
| `tests/Warehouse.Tests` | tests for every layer |
