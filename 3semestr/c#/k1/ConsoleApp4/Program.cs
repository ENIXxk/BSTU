using System;

class Program
{
    static void Main()
    {
        var cort1 = (id: 10, name: "Alex", namechar: 'A', uni: "Bel State Technological Uni", ulng: 18446744);

        Console.WriteLine(cort1.ToString());
        Console.WriteLine(cort1.id);
        Console.WriteLine(cort1.name);
        Console.WriteLine(cort1.ulng);

        (int id, string name, char namechar, string uni, long ulng) = cort1;
        Console.WriteLine(name);
        (int id2, _, char namechar2, string uni2, _) = cort1;
        Console.WriteLine(namechar2);
        var cort2 = (id: 10, name: "Alex", namechar: 'A', uni: "Bel State Technological Uni", ulng: 18446744);
        var cort3 = (id: 10, name: "Bob", namechar: 'B', uni: "Bel State Technological Uni", ulng: 18446744);

        Console.WriteLine(cort1 == cort2);
        Console.WriteLine(cort2 == cort3);


    }
}