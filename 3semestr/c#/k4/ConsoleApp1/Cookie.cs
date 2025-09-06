using System;

public class Cookie : Candy, ICand
{
    protected string cookieName;
    private int cookieId;
    public override string CandName {  get { return cookieName; } }
    public override int CandId { get { return cookieId; } }

    public Cookie(string name, int id) : base(name, id)
    {
        cookieName = name;
        cookieId = id;
    }

    public override void PrintCand()
    {
        Console.WriteLine($"ID печенья: {CandId}");
        Console.WriteLine($"Название печенья: {CandName}");
        Console.WriteLine("Состав печенья:");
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
