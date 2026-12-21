namespace Warehouse.Domain;

// A missing bound means there is no limit on that side.
public record ValueRange<T>(T? Min = null, T? Max = null) where T : struct, IComparable<T>
{
    public bool Contains(T value) =>
        (Min is null || value.CompareTo(Min.Value) >= 0) &&
        (Max is null || value.CompareTo(Max.Value) <= 0);

    public bool IsReversed => Min is not null && Max is not null && Min.Value.CompareTo(Max.Value) > 0;
}
