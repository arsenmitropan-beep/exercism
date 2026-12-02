public static class VariableLengthQuantity
{
    private const uint SevenBitMask = 0x7FU;
    private const uint ContinuationBit = 0x80U;

    public static uint[] Encode(uint[] numbers)
    {
        if (numbers is null)
        {
            throw new ArgumentNullException(nameof(numbers));
        }

        var result = new List<uint>();

        foreach (uint number in numbers)
        {
            var chunks = new List<uint>();
            uint current = number;

            do
            {
                chunks.Add(current & SevenBitMask);
                current >>= 7;
            } while (current > 0);

            for (int i = chunks.Count - 1; i >= 0; i--)
            {
                bool isLastByte = i == 0;
                uint encodedByte = isLastByte
                    ? chunks[i]
                    : chunks[i] | ContinuationBit;

                result.Add(encodedByte);
            }
        }

        return result.ToArray();
    }

    public static uint[] Decode(uint[] bytes)
    {
        if (bytes is null)
        {
            throw new ArgumentNullException(nameof(bytes));
        }

        var result = new List<uint>();
        uint currentValue = 0;
        bool hasIncompleteSequence = false;

        foreach (uint b in bytes)
        {
            currentValue = (currentValue << 7) | (b & SevenBitMask);

            if ((b & ContinuationBit) == 0)
            {
                result.Add(currentValue);
                currentValue = 0;
                hasIncompleteSequence = false;
            }
            else
            {
                hasIncompleteSequence = true;
            }
        }

        if (hasIncompleteSequence)
        {
            throw new InvalidOperationException("Incomplete VLQ byte sequence.");
        }

        return result.ToArray();
    }
}