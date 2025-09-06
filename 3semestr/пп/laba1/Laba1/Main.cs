using System;

namespace lab1
{
    public class Program
    {
        static void Main()
        {
            //FIrst 
            Console.WriteLine("First\n");
            First first1 = new First();
            First first2 = new First(11111, 222222);
            First first3 = new First(first2);


            Console.WriteLine(first1.pubStr);
            Console.WriteLine(first2.pbum2);
            Console.WriteLine(first3.Gdate);

            first1.Print();

            //Second
            Console.WriteLine("Second");
            Second second1 = new Second();
            Second second2 = new Second(5, "second1");
            Second second3 = new Second(second2);

            second1.Method();
            second1.prop = 4;

            Console.WriteLine(second1.pubStr);
            Console.WriteLine(second2.pubStr);
            Console.WriteLine(second3.Gdate);

            Console.WriteLine($"{second1.prop}");
            second1.Print();

            Console.WriteLine("\n\nFourth\n");
            Fourth fourth1 = new Fourth();
            fourth1.Method3();
            fourth1.Method3to4();
        }
    }
}