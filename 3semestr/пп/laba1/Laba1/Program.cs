using System;
namespace lab1
{
    public class First
    {
        private int _id = 2234001;
        private const string _name = "Alex";
        public int pbum = 803355234;
        public int pbum2 = 803382756;
        public string pubStr = "Someone";
        protected int protNum = 109;
        protected const string surname = "Coul";
        protected DateTime protDate = DateTime.MinValue;
        public DateTime date;
        public DateTime Gdate { get { return date; } set { } }
        private DateTime pdate;
        private DateTime Gpdate { get { return pdate; } set { } }
        protected DateTime prdate;
        protected DateTime Gprdate { get { return prdate; } set { } }

        private string name;
        public First()
        {
            name = "Tula";
            Console.WriteLine($"Имя присвоено.(Статический конструктор)");
        }
        public First(First copy)
        {
           Gdate = copy.date;
            Console.WriteLine("Копирующий конструктор");
        }
        public First(int pbum, int pbum2)
        {
            Console.WriteLine("Конструктор по параметрам");
            this.pbum2 = pbum;
            this.pbum = pbum2;
        }
        public void Print()
        {
            Console.WriteLine($"Имя: {name}");
        }

        private string nameSec;
        private void SecondМ()
        {
            nameSec = "Syberia";
            Console.WriteLine("Имя №2 присвоено.");

        }
        private void Print1()
        {
            Console.WriteLine($"Имя: {name}, Имя №2: {nameSec}");
        }
    }
}