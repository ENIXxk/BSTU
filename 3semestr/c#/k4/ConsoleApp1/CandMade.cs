using System;
using System.Runtime.CompilerServices;
using static Program;

public abstract class CandMade:ICand
{
    public abstract bool SomeMth();
    private List<string> consist = new List<string>();
    protected int calories;
    protected int proteins;
    protected int fats;
    protected int carbons;
    protected string? cost;
    protected int sugar;
    protected double weight;
    public static int MaxSug { get; } = 50;
    public static int MinSug { get; } = 2;
    public abstract string CandName { get; }
    public abstract int CandId { get; }
    public abstract void PrintCand();
    public List<string> Consist
    {
        get { return new List<string>(consist); } 
        set{if (value != null) consist = new List<string>(value);}
    }
    public WeightInfo WeightInfo { get; private set; }
    public int Sugar
    {
        get { return sugar; }
        set { sugar = value; }
    }
    public double Weight { get {return weight;}
        set { weight = value; } }

    public int Calories
    {
        get { return calories; }
        set { calories = value; }
    }

    public int Proteins
    {
        get { return proteins; }
        set { proteins = value; }
    }

    public int Fats
    {
        get { return fats; }
        set { fats = value; }
    }

    public int Carbons
    {
        get { return carbons; }
        set { carbons = value; }
    }

    public string Cost
    {
        get { return cost; }
        set { cost = value; }
    }
    public void SetValues(int cals, int prots, int fat, int carbs, string cost, int sug, double weight) {
        Calories = cals;
        Proteins = prots;
        Fats = fat;
        Carbons = carbs;
        Cost = cost;
        Sugar = sug;
        WeightInfo = new WeightInfo(weight);
    }
    public override string ToString()
    {
        return $"{GetType().Name}: {CandName} (ID: {CandId}), " +
               $"Калории: {Calories}, Белки: {Proteins}, Жиры: {Fats}, " +
               $"Углеводы: {Carbons}, Цена: {Cost}, Сахар: {Sugar} Состав: {string.Join(", ", Consist)}";
    }
    public override bool Equals(object obj)
    {
        if (obj is Candy otherCandy)
        {
            return this.CandId == otherCandy.CandId &&
                   this.CandName == otherCandy.CandName;
        }
        return false;
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(CandId, CandName);
    }
}