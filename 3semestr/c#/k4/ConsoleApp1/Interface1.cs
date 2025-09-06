using System;
public interface ICand
{
    string CandName { get; }
    int CandId { get; }
    List<string> Consist { get; set; }
    int Calories { get; set; }
    int Proteins { get; set; }
    int Fats { get; set; }
    int Carbons { get; set; }
    string Cost { get; set; }
    void PrintCand();
    void SetValues(int cals, int prots, int fat, int carbs, string cost, int sugar, double wght);
}