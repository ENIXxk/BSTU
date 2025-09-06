using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 3, 9, 1, 7 };
        string text = "Hello";

        var result = local(numbers, text);

        Console.WriteLine("Максимальный элемент: " + result.max);
        Console.WriteLine("Минимальный элемент: " + result.min);
        Console.WriteLine("Сумма элементов: " + result.sum);
        Console.WriteLine("Первая буква строки: " + result.firstLetter);
    }

    static (int max, int min, int sum, char firstLetter) local(int[] arr, string str)
    {
        int max = arr[0];
        int min = arr[0];
        int sum = 0;

        foreach (var number in arr)
        {
            if (number > max) max = number;
            if (number < min) min = number;
            sum += number;
        }
        char firstLetter = str.Length > 0 ? str[0] : '\0'; 

        return (max, min, sum, firstLetter);
    }
}