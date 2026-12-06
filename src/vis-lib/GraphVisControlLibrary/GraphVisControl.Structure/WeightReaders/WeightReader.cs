namespace AVGA.GraphVisControlLibrary;

public static class WeightReader<T>
{
    /// <summary>
    /// Tries to convert edge weight value from text to provided type.
    /// </summary>
    /// <param name="weightParts">A list of string values representing edge weight.</param>
    /// <returns>A read value of edge weight.</returns>
    /// <exception cref="InvalidDataCountException">Thrown if there is an invalid weightParts count.</exception>
    /// <exception cref="InvalidReadTypeException">Thrown if a value was wrongly converted.</exception>
    /// <exception cref="TypeCannotBeReadException{T}">Thrown if a value cannot be converted to provided type.</exception>
    public static T Read(List<string> weightParts)
    {
        if (weightParts.Count != 1)
        {
            throw new InvalidDataCountException(weightParts.Count + 2, 3);
        }

        var converter = TypeDescriptor.GetConverter(typeof(T));

        if (converter is not null)
        {
            T? readW = (T?)converter.ConvertFromString(weightParts[0]);

            if (readW is null)
            {
                throw new InvalidReadTypeException(weightParts[0]);
            }

            return readW;
        }

        throw new TypeCannotBeReadException<T>();
    }
}
