namespace AVGA.GraphLibrary;

/// <summary>
/// Used to check if capacity has positive value or 0.
/// </summary>
internal static class CapacityValidator<T>
    where T : INumber<T>
{
    /// <summary>
    /// Checks if capacity is valid. If not, throws an exception.
    /// </summary>
    /// <param name="capacity">Capacity value.</param>
    /// <exception cref="NegativeCapacityException{T}">Thrown if capacity has negative value.</exception>
    internal static void IsValid(T capacity)
    {
        if (capacity <= T.Zero)
        {
            throw new NegativeCapacityException<T>(capacity);
        }
    }
    /// <summary>
    /// Checks if edge is valid.
    /// </summary>
    /// <param name="capacity">Capacity value.</param>
    /// <returns>If capacity has positive value (or 0).</returns>
    internal static bool CheckIfValid(T capacity)
    {
        return capacity > T.Zero;
    }
}
