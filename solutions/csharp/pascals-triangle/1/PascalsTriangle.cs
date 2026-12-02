using System;
using System.Collections.Generic;
using System.Linq;

public static class PascalsTriangle
{
    public static IEnumerable<IEnumerable<int>> Calculate(int rows)
    {
        if (rows < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rows), "Number of rows cannot be negative.");
        }

        if (rows == 0)
        {
            return Enumerable.Empty<int[]>();
        }

        var triangle = new List<int[]>(rows);

        for (int rowIndex = 0; rowIndex < rows; rowIndex++)
        {
            var currentRow = new int[rowIndex + 1];
            currentRow[0] = 1;
            currentRow[rowIndex] = 1;

            if (rowIndex >= 2)
            {
                int[] previousRow = triangle[rowIndex - 1];
                for (int colIndex = 1; colIndex < rowIndex; colIndex++)
                {
                    currentRow[colIndex] = previousRow[colIndex - 1] + previousRow[colIndex];
                }
            }

            triangle.Add(currentRow);
        }

        return triangle;
    }
}