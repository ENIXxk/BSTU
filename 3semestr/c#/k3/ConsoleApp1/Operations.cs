using System;
using System.Text.RegularExpressions;

public static class StatisticOperations
{
    public static string FindCarNumber(this string input)
    {
        var regex = new Regex(@"\b\d{4}\s([A-Z]{2}|[a-z]{2})\s[1-7]\b");
        var match = regex.Match(input);
        return match.Success ? match.Value : "Номер не найден";
    }
    public static int DiffMM(this Matrix matrix)
    {
        int max = int.MaxValue;
        int min = int.MinValue;

        for (int i = 0; i < matrix.rows; i++)
        {
            for (int j = 0; j < matrix.cols; j++)
            {
                if (matrix[i, j] > max) max = matrix[i, j];
                if (matrix[i, j] < min) min = matrix[i, j];
            }
        }
        return max - min;
    }

    public static int SumMainDiagonal(this Matrix matrix)
    {
        int sum = 0;
        for (int i = 0; i < Math.Min(matrix.rows, matrix.cols); i++)
        {
            sum += matrix[i, i];
        }
        return sum;
    }
    public static int CountEl(Matrix matrix)
    {
        return matrix.rows * matrix.cols;
    }


}