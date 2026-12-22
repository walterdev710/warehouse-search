# Progress report

Project: Bed Linens and Dishes Warehouse, a C# console application.
Developer: Abdullabek (Abdullabek_Adilov@student.itpu.uz)

## Work plan

The course guide lays the work out over 11 weeks. I did it in a much shorter time, so the dates below are the real ones.

| # | Stage | Start date | End date | Comment |
| --- | --- | --- | --- | --- |
| 1 | Task clarification | 2026-12-21 | 2026-12-21 | Subject area, requirements and estimate sheet |
| 2 | Analysis | 2026-12-21 | 2026-12-21 | Basic, additional and advanced functionality |
| 3 | Use cases | 2026-12-21 | 2026-12-21 | See below |
| 4 | Search for solutions | 2026-12-21 | 2026-12-21 | Layered architecture |
| 5 | Software development | 2026-12-21 | 2026-12-21 | One commit or more for each layer, with its tests |
| 6 | Development completion | 2026-12-21 | 2026-12-21 | Use cases checked, report filled in |
| 7 | Presentation | not yet | not yet | Due by 2026-12-22 |

## Analysis

A warehouse worker needs to find an item quickly and see its price and how many are left. The stock is of two kinds. Bed linen has a size (single, double, 50x70 and so on) and dishes are sold in sets with a number of pieces. Both have an ID, name, category, price, quantity and material.

Basic functionality (MVP):

- read the inventory from a text file
- show the start screen with the program and developer information and the menu
- list all products in a chosen order
- search by ID, name, category, type and material
- show the details of one product
- exit

Additional functionality:

- price and quantity ranges, combined with the other filters
- low stock list
- export of the last results to a text file
- wrong lines in the inventory file are reported and skipped
- another inventory file can be given when the program starts

Advanced functionality, for the future:

- adding, changing and removing products
- a database instead of the text file
- user accounts
- a graphical or web interface

## Use cases

| Use case | Action | Result |
| --- | --- | --- |
| Get to know the program | Start it without arguments | Name, version, creation date, developer and menu are shown, then it waits for a command |
| Browse the stock | `list price desc` | All products, most expensive first |
| Find by several parameters | `search type=linen material=cotton maxprice=40` | Only the cotton bed linen up to 40 |
| Nothing matches | `search name=sofa` | "No products found." |
| See one product | `details 201` | All fields of product 201 |
| Check what is running out | `low-stock 5` | Products with 5 or fewer, lowest first |
| Keep the results | `export results.txt` after a search | The results are saved to a new file |
| Wrong input | `search minprice=abc` | A message says what is wrong and the program goes on |
| Damaged inventory file | Start with `samples/broken_inventory.txt` | Each wrong line is reported, the good ones are loaded |
| Leave | `exit` | "Goodbye!" and the program closes |

## Solution

I chose a layered architecture, with one project for each layer.

```
View  ->  Controllers  ->  Services  ->  Domain  <-  DataAccess
```

- Domain has the product classes and the repository and exporter interfaces. It depends on nothing.
- DataAccess implements those interfaces with text files.
- Services sorts and searches the products.
- Controllers checks the command arguments and returns a result object.
- View is the only project that uses the console. Its `Program.cs` also creates the objects and connects them, which is why it references every other project.

A layer gets what it needs through its constructor, as an interface. The tests use this to give the service and the controller products kept in memory instead of a file.

On the OOP side, `BedLinen` and `Dish` inherit from the abstract class `Product`. Each one says what its extra field is called, so the output code does not have to check which kind it has.

I did not use a test framework or any other NuGet package. The tests are a console program with a small runner. It covers each layer separately and has one test that goes through all of them with a temporary file.

## Progress

All the layers are written. Domain has the product classes and interfaces, DataAccess reads the inventory and writes exports, Services sorts and searches, Controllers handles every command and checks its input, and View has the start screen, menu and tables. Each layer has tests, there is one integration test, and all of them pass.

## Completion reflection

| Level | Done |
| --- | --- |
| Basic | 100% |
| Additional | 100% |
| Advanced | 0% |

The advanced items were listed as future work and were not started.

The main difference from the plan is the schedule. The guide expects 11 weeks with checkpoints along the way, but the work was done in a short time before the deadline, so there were no intermediate checkpoints.

### What went well

- The layers stayed separate. Each layer has its own tests, and the service and controller tests run on products kept in memory, with no file.
- All basic and additional functionality works, and the integration test goes through every layer.
- Wrong lines in the inventory file are reported and skipped, so the program does not stop on bad data.

### What went badly

- The work was done in a very short time. There were no intermediate results to show the instructor and no feedback before the end.
- The plan dates were all the same day, so the plan did not help to track progress.

### What was unnecessary or missing

- Nothing in the code was unnecessary, because the advanced items were left out on purpose.
- Missing: adding, changing and removing products, a database instead of the text file, and a graphical interface.

### What needs more focus or time

- Testing with larger inventory files and unusual input, such as very long names or prices with a comma.
- The view layer has the fewest tests, because most of its work is printing.

### Recommendations for improvement

- Plan the stages with real dates and show an intermediate result at the end of each one.
- Add product editing first, then a database behind the same repository interface, so the other layers do not change.
- Keep the report updated after each stage, not at the end.

## Demonstration scenario

1. Start the program and show the start screen.
2. `list price desc`, then `list name`.
3. `search type=linen material=cotton maxprice=40`.
4. `search category="duvet covers" minqty=1`.
5. `search name=sofa` to show the "nothing found" message.
6. `details 201`.
7. `low-stock 5`, then `export low.txt` and open the file.
8. Type a few wrong commands: `dance`, `list colour`, `search minprice=abc`.
9. `exit`.
10. Start again with `samples/broken_inventory.txt`.
11. Run the tests.
