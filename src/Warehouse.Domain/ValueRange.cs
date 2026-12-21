namespace Warehouse.Domain;

// A missing bound means there is no limit on that side.
public record ValueRange<T>(T? Min = null, T? Max = null) where T : struct, IComparable<T>
{
    public bool Contains(T value) =>
        (Min is not { } min || value.CompareTo(min) >= 0) &&
        (Max is not { } max || value.CompareTo(max) <= 0);

    public bool IsReversed => Min is { } min && Max is { } max && min.CompareTo(max) > 0;
}
