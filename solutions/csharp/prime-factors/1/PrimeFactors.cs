public static class PrimeFactors
{
    public static long[] Factors(long number)
    {
        if (number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Number must be a positive integer.");
        }

        var factors = new List<long>();
        long remaining = number;

        for (long divisor = 2; divisor * divisor <= remaining; divisor++)
        {
            while (remaining % divisor == 0)
            {
                factors.Add(divisor);
                remaining /= divisor;
            }
        }

        if (remaining > 1)
        {
            factors.Add(remaining);
        }

        return factors.ToArray();
    }
}