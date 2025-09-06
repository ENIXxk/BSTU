using System;
using System.Security.Cryptography;

namespace lab1
{
    public class Second : First, InterFaceF
    {
        public event EventHandler? EventInter;
        public int prop { get; set; }

        public int this[int index]
        {
            get { return protNum; }
            set { protNum = 107; }
        }

        public Second()
        {
            Console.WriteLine("Конструктор по умолчанию");
        }

        public Second(Second c)
        {
            Console.WriteLine("Конструктор копирования");
            Gdate = c.protDate;
        }

        public Second(int pbum, string pubStr)
        {
            Console.WriteLine("Конструктор с параметрами");
            this.pbum = pbum;
            this.pubStr = pubStr;
        }

        public void Method()
        {
            Console.WriteLine("метод InterFace в Second");

        }
    }
}