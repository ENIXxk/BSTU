using System;

namespace lab1
{
    public class Fourth : Third
    {
        private string prStrFth = "Строка класса 4 под стражей";
        public Fourth() { Console.WriteLine("Статический конструктор Fourth"); }
        public void Method4() { Console.WriteLine("Метод класса Fourth"); }
        public void Method3to4() {
            Console.WriteLine($"Защищенная строка Third: {prStrThd}");
            Console.WriteLine($"Приватная строка Fourth: {prStrFth}");
        }
    }

}