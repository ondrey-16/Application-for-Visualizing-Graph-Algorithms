namespace AVGA.GraphVisControlLibrary;

public static class CostNetworkWeightReader<TCapacity, TCost>
{
    public static (TCapacity, TCost) Read(List<string> weightParts)
    {
        if (weightParts.Count != 2)
        {
            throw new InvalidDataCountException(weightParts.Count + 2, 4);
        }

        var converterCapacity = TypeDescriptor.GetConverter(typeof(TCapacity));
        var converterCost = TypeDescriptor.GetConverter(typeof(TCost));

        TCapacity? readCapacity;
        TCost? readCost;

        if (converterCapacity is null || converterCost is null)
        {
            throw new TypeCannotBeReadException<(TCapacity, TCost)>();
        }

        readCapacity = (TCapacity?)converterCapacity.ConvertFromString(weightParts[0]);

        if (readCapacity is null)
        {
            throw new InvalidReadTypeException(weightParts[0]);
        }

        readCost = (TCost?)converterCost.ConvertFromString(weightParts[1]);

        if (readCost is null)
        {
            throw new InvalidReadTypeException(weightParts[1]);
        }

        return (readCapacity, readCost);
    }
}
