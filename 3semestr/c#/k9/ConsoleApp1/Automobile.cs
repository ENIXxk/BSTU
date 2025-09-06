public class Automobile
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }

    public Automobile(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }

    public override string ToString()
    {
        return $"{Brand} {Model} ({Year})";
    }
    public override bool Equals(object obj)
    {
        if (obj is Automobile other)
        {
            return Brand == other.Brand && Model == other.Model && Year == other.Year;
        }
        return false;
    }
}