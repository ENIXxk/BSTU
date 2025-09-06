using Exceptions;
using System;
public class KidsPresentController
{
    private KidsPresent presentK;
    protected double AWeight = 0;
    protected double minV;
    protected double maxV;
    protected double sminV;
    protected double smaxV;
    public KidsPresentController(KidsPresent presentK)
    {
        this.presentK = presentK;
    }
    public double GetWeight()
    {
        AWeight = 0;

        foreach (var candy in presentK.GetCandies())
        {
            AWeight += candy.WeightInfo.Weight;
        }
        return AWeight;
    }

    public CandMade FindCandie()
    {
        Console.WriteLine("Введите начальное значение диапазона: ");
        string minInput = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(minInput))
        {
            throw new NullException("Начальное значение диапазона пустое.");
        }
        int minV = Convert.ToInt32(minInput);

        Console.WriteLine("Введите конечное значение диапазона: ");
        string maxInput = Console.ReadLine();
        ////->
        if (string.IsNullOrWhiteSpace(maxInput))
        {
            throw new NullException("Конечное значение диапазона пустое.");
        }
        ////<-
        int maxV = Convert.ToInt32(maxInput);
        ////->
        if(minV < CandMade.MinSug)
        {
            throw new ExceptionOutOfRng(minV, CandMade.MinSug, CandMade.MaxSug);
        }
        if (maxV > CandMade.MaxSug)
        {
            throw new ExceptionOutOfRng(maxV, CandMade.MinSug, CandMade.MaxSug);
        }
        ////<- 
        foreach (var candie in presentK.GetCandies())
        {
            if (candie.Sugar >= minV && candie.Sugar <= maxV)
            {
                return candie;
            }
        }
        return null;
    }
    public void SortCandies()
    {
        var candies = presentK.GetCandies();
        Console.WriteLine("Конфеты отсортированы по количеству калорий:");
        var sortedCandies = candies.OrderBy(candy => candy.Calories);
        foreach (var candy in sortedCandies)
        {
            candy.PrintCand();
        }
    }
}