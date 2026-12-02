public static class LargestSeriesProduct
{
    public static long GetLargestProduct(string digits, int span)
    {
        if (digits is null)
        {
            throw new ArgumentException("Input string cannot be null.", nameof(digits));
        }

        if (span < 0 || span > digits.Length)
        {
            throw new ArgumentException("Span must be between 0 and the length of digits.", nameof(span));
        }

        for (int i = 0; i < digits.Length; i++)
        {
            if (digits[i] < '0' || digits[i] > '9')
            {
                throw new ArgumentException("Input string must contain only digits.", nameof(digits));
            }
        }

        if (span == 0)
        {
            return 1;
        }

        long maxProduct = 0;

        for (int i = 0; i <= digits.Length - span; i++)
        {
            long product = 1;
            for (int j = 0; j < span; j++)
            {
                product *= digits[i + j] - '0';
            }

            if (product > maxProduct)
            {
                maxProduct = product;
            }
        }

        return maxProduct;
    }
}