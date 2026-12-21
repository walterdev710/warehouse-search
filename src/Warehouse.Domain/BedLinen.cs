namespace Warehouse.Domain;

public class BedLinen : Product
{
    public const string TypeName = "linen";

    public BedLinen(int id, string name, string category, decimal price, int quantity, string material, string size)
        : base(id, name, category, price, quantity, material)
    {
        Size = Required(size, "size");
    }

    public string Size { get; }

    public override string Type => TypeName;
    public override string ExtraLabel => "Size";
    public override string ExtraValue => Size;
}
