using System;
namespace lab1
{
    public class Third
    {
        protected string prStrThd = "Third string";
        public Third()
        {
            Console.WriteLine("статический конструктор Third");
        }
        public void Method3()
        {
            Console.WriteLine("Метод класса Third");
        }
    }
}
