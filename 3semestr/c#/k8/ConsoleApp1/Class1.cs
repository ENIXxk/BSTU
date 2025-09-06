using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Class1
    {
        public delegate int MyDelegate(int num);
        public event MyDelegate cmEvent;
        public void Trigger(int message)
        {
            cmEvent?.Invoke(message);
        }

    }
    public class Programm
    {

        public static void Main()
        {
            Class1 obj1 = new Class1();
            Programm hand = new Programm();
            obj1.cmEvent += hand.someMth;
            obj1.Trigger(1);
        }
        public int someMth(int num)
        {
            Console.WriteLine("Event.");
            return 0;
        }
    }
}
