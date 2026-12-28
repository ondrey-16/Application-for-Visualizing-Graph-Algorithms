namespace AVGA.GraphLibrary;

public class NegativeCapacityException<T> : Exception
    where T : INumber<T>
{
    public NegativeCapacityException(T capacity)
        : base($"Capacity {capacity} is negative.")
    { }
}
