using System;
using System.Text.Json.Serialization;
using Exceptions;
public class Candy : CandMade, ICand
{
    public override bool SomeMth()
    {
        return true;
    }
    protected string candName;
    private int candId;
    [JsonPropertyName("name")]
    public override string CandName
    {
        get { return candName; }
        set { candName = value; }
    }

    [JsonPropertyName("id")]
    public override int CandId
    {
        get { return candId; }
        set { candId = value; }
    }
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
    public Candy() { }
    public Candy(string name, int id)
    {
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
