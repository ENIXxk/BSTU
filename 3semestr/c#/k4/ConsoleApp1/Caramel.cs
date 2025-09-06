using Exceptions;
using System;
using System.Net;

public class Caramel : Candy, ICand
{
    protected string carmlName;
    private int carmlId;

    public string CandName { get { return carmlName; } }
    public int CandlId { get { return carmlId; } }

    private string typeCarml;
    private float stringin;
    public string TypeCarml { get { return typeCarml; } }
    public float Stringin {  get { return stringin; } }
    public Caramel(string name, int id, string typ) : base(name, id)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidNameException("Имя не может быть пустым.");
        }
        if (id <= 0)
        {
            throw new InvalidIdException("Идентификатор должен быть положительным числом.");
        }
        carmlName = name;
        carmlId = id;
        typeCarml = typ;
    }

    public void PrintCand()
    {
        Console.WriteLine($"ID карамели: {CandId}");
        Console.WriteLine($"Название карамели: {CandName}");
        Console.WriteLine($"Тип карамели: {typeCarml}");
        Console.WriteLine($"Калории: {Calories}");
        Console.WriteLine($"Белки: {Proteins}");
        Console.WriteLine($"Жиры: {Fats}");
        Console.WriteLine($"Углеводы: {Carbons}");
        Console.WriteLine($"Сахар: {Sugar}");
        Console.WriteLine($"Цена: {Cost}");
        Console.WriteLine("////////////////////////////////////");
    }
}
