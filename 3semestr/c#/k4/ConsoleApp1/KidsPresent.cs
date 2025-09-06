using Exceptions;
using System;

public class KidsPresent
{

    private List<CandMade> candies;
    private string presentName;
    public string PresentName { get { return presentName; } set { } }
    public KidsPresent(List<CandMade> cand) {
        this.candies = cand;
    }
    public void PrintAllCands()
    {
        foreach (var candy in candies)
        {
            Console.WriteLine(candy);
        }
    }
    public List<CandMade> GetCandies() {  return candies; }
    public void AddToPresent(CandMade candy) { 
        candies.Add(candy);
    }
    public void RemoveFromPresent(CandMade candy) {  candies.Remove(candy); }
    public void GetName(string str)
    {
        if (str.Length > 15) { throw new NameTooLongException(str); }
        else { PresentName = str; }
    }
}
