using System;

class Program
{
    static void Main()
    {
        int[,] matrix = new int[3, 3]
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        Console.WriteLine("Двумерный массив (матрица):");
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j],3} ");
            }
            Console.WriteLine();
        }

        string[] stringArray = { "Первый", "Второй", "Третий" };

        Console.WriteLine("Содержимое массива:");
        foreach (var str in stringArray)
        {
            Console.WriteLine(str);
        }
        Console.WriteLine($"Длина массива: {stringArray.Length}");

        Console.Write("Введите индекс элемента для изменения (0-2): ");
        int index = int.Parse(Console.ReadLine());
        Console.Write("Введите новое значение: ");
        string newValue = Console.ReadLine();

        if (index >= 0 && index < stringArray.Length)
        {
            stringArray[index] = newValue;
            Console.WriteLine("Массив после изменения:");
            foreach (var str in stringArray)
            {
                Console.WriteLine(str);
            }
        }
        else
        {
            Console.WriteLine("Некорректный индекс.");
        }

        double[][] jaggedArray = new double[3][];
        jaggedArray[0] = new double[2]; // 2 
        jaggedArray[1] = new double[3]; // 3 
        jaggedArray[2] = new double[4]; // 4 

        for (int i = 0; i < jaggedArray.Length; i++)
        {
            Console.WriteLine($"Введите {jaggedArray[i].Length} вещественных числа для строки {i + 1}:");
            for (int j = 0; j < jaggedArray[i].Length; j++)
            {
                while (true)
                {
                    Console.Write($"Число {j + 1}: ");
                    string input = Console.ReadLine();
                    if (double.TryParse(input, out double value))
                    {
                        jaggedArray[i][j] = value;
                        break; 
                    }
                    else
                    {
                        Console.WriteLine("Некорректный ввод. Пожалуйста, введите вещественное число.");
                    }
                }
            }
        }
        Console.WriteLine("Ступенчатый массив:");
        for (int i = 0; i < jaggedArray.Length; i++)
        {
            foreach (var item in jaggedArray[i])
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        var array = new[] { 1, 2, 3, 4, 5 }; 
            var message = "Это строка"; 

            Console.WriteLine("Массив:");
            foreach (var item in array)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine($"Сообщение: {message}");
        }
    }
