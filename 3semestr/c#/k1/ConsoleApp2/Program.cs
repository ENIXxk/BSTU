using System;
using System.Text;
class strProgramm
{
    static void Main()
    {
        string str1 = "Hello";
        string str2 = "Hello";
        string str3 = ", Alex Surname";

        bool areEqual = str1 == str2;
        bool areEqual1 = str1 == str3;

        Console.WriteLine($"Равенство строки 1 и 2: {areEqual}");
        Console.WriteLine($"Равенство строки 2 и 3: {areEqual1}");

        string concatenated = str1 + " " + str3;

        string copied = string.Copy(str3);

        string substring = str3.Substring(3, 7);

        string[] words = str3.Split(' ');

        string inserted = str3.Insert(2, " inserted string ");

        string removed = str3.Replace("Alex", "");

        string interpolated = $"Строка 1: {str1}, Строка 2: {str2}";
        Console.WriteLine($"Сцепление: {concatenated}");
        Console.WriteLine($"Копирование: {copied}");
        Console.WriteLine($"Подстрока: {substring}");
        Console.WriteLine($"Слова: {string.Join(" | ", words)}");
        Console.WriteLine($"Вставка: {inserted}");
        Console.WriteLine($"Удаление: {removed}");
        Console.WriteLine($"Интерполяция: {interpolated}");

        string emptyStr = "";
        string nullStr = null;
        
        bool isEmpty = string.IsNullOrEmpty( emptyStr );
        bool isNull = string.IsNullOrEmpty( nullStr );
        Console.WriteLine($"Пустая строка: {isEmpty}");
        Console.WriteLine($"Null строка: {isNull}");

        StringBuilder strBuild = new StringBuilder("Why there is so much tasks?!");

        strBuild.Remove(4, 9);

        strBuild.Insert(0, "Hello! ");
        strBuild.Append(" Don't get it.");

        Console.WriteLine(strBuild.ToString());


    }
}

