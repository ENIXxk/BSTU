using Exceptions;
using System;

public sealed class ChocoCand : Candy, ICand
{
    protected string chocoName;
    private int chocoId;
    public override string CandName { get { return chocoName; } }
    public override int CandId { get { return chocoId; } }
    public ChocoCand(string name, int id) : base(name, id)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidNameException("Имя не может быть пустым.");
        }
        if (id <= 0)
        {
            throw new InvalidIdException("Идентификатор должен быть положительным числом.");
        }
        chocoName = name;
        chocoId = id;
    }
    public override void PrintCand()
    {
        Console.WriteLine($"ID шоколадной конфеты: {CandId}");
        Console.WriteLine($"Название шоколадной конфеты: {CandName}");
        Console.WriteLine("Состав шоколадной конфеты:");
        foreach (var ingredient in Consist)
        {
            Console.WriteLine(ingredient);
        }
        Console.WriteLine($"Калории: {Calories}");
        Console.WriteLine($"Белки: {Proteins}");
        Console.WriteLine($"Жиры: {Fats}");
        Console.WriteLine($"Углеводы: {Carbons}");
        Console.WriteLine($"Сахар: {Sugar}");
        Console.WriteLine($"Цена: {Cost}");
        Console.WriteLine("////////////////////////////////////");

    }
}