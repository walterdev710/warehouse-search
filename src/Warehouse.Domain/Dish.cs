using System.Globalization;

namespace Warehouse.Domain;

public class Dish : Product
{
    public const string TypeName = "dish";

    public Dish(int id, string name, string category, decimal price, int quantity, string material, int pieces)
        : base(id, name, category, price, quantity, material)
    {
        if (pieces <= 0)
        {
            throw new ArgumentException("pieces must be a positive number");
        }

        Pieces = pieces;
    }

    public int Pieces { get; }

    public override string Type => TypeName;
    public override string ExtraLabel => "Pieces";
    public override string ExtraValue => Pieces.ToString(CultureInfo.InvariantCulture);
}
