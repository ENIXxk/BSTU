using System;

public class CandyBox
{
    private List<CandMade> candies;
    public List<CandMade> Candies {  get { return candies; } }
    public CandyBox() { candies = new List<CandMade>(); }
    public void AddCandy(List<CandMade> candyList) { foreach(CandMade toAdd in candyList) candies.Add(toAdd); }
    public void AddCandy(List<CandMade> candyList) { foreach(CandMade toAdd in candyList) candies.Add(toAdd); }
    public bool RemoveCandy(int candyId)
    {
        var candyToRemove = Candies.Find(c => c.CandId == candyId);
        if (candyToRemove != null)
        {
            Candies.Remove(candyToRemove);
            return true;
        }
        return false;
    }
    public void PrintAllCandies()
    {
        Console.WriteLine("Содержимое коробки конфет:");
        foreach (var candy in candies)
        {
            candy.PrintCand();
            Console.WriteLine(); 
        }
    }
}