using System;
class intProgramm
{
    static void Main(string[] args)
    {
        //int int double string
        (int num, int num1, double dnum, string str) cort1;
        cort1.num = 1;
        cort1.num1 = 2;
        cort1.dnum = 12.5;
        cort1.str = "some string";

        Console.WriteLine("Введи желаемую оценку за экзамен(1-10)");
        int Grade = Convert.ToInt32(Console.ReadLine());
        if(Grade < 10 & Grade > 0)
        Console.WriteLine($"Молодец, твоя оценка за экзамен: {Grade}");
        int a = 2;
        Console.WriteLine("int:" + a);
        string str = a.ToString();
        Console.WriteLine("string:" + str + " плюс 2 = 3");
        bool b = a.Equals(a);
        Console.WriteLine("bool:" + b);
        short sA = -3000;
        Console.WriteLine("short:" + sA);
        float fA = 13.44F;
        Console.WriteLine("float:" + fA);
        double dA = 13.45;
        System.Console.WriteLine("double" + dA);

        double d = 9.78;
        int i = (int)d;

        object o = "some string";
        string ostr = (string)o;

        bool flag = true;
        float fflag = (float)(flag ? 1 : 0);

        long l = 123456789;
        short s = (short)l;

        char c = 'V';
        int ic = (int)c;
        ///////////
        int ni = 1235566;
        long lni = ni;

        float f = 3.14f;
        double df = f;

        char nc = 'A';
        int ncode = nc;

        int num = 42;
        double dnum = num;

        short lnum = 23;
        long snum = lnum;

        //упаковка распаковка 

        double box = 12.4;
        object bobj = box;
        double unbox = (double)bobj;
        Console.WriteLine(unbox);

        var vnum = 5;
        Console.WriteLine($"неявно типизированное действие(var + num): {vnum + 6}");
        //vnum = "str";
        //Console.WriteLine($"неявно типизированное действие(var + num): {vnum + 6}");

    }

};
