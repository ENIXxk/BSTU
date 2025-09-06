using System;
using Exceptions;
public class Candy : CandMade, ICand, I2 {
    public override bool SomeMth()
    {
        return true;
    }
    bool I2.SomeMth() { return false; }
    protected string candName;
    private int candId;
    public override string CandName { get { return candName; } }
    public override int CandId { get { return candId; } }
    public override void PrintCand()
    {
        Console.WriteLine($"ID конфеты: {CandId}");
        Console.WriteLine($"Название конфеты: {CandName}");
        Console.WriteLine("Состав конфеты:");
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
    public Candy(string name, int id) {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidNameException("Имя не может быть пустым.");
        }
        if (id <= 0)
        {
            throw new InvalidIdException("Идентификатор должен быть положительным числом.");
        }
        candName = name;
        candId = id;
}
}
