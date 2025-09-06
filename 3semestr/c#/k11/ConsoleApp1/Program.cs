class Program
{
    public static void Main()
    {
    Reflect.GetNameAssembly(typeof(First));
        if (Reflect.ExistPublic(typeof(First)))
        {
            Console.WriteLine("Публичные конструкторы есть.");
        }
        else
        {
            Console.WriteLine("Публичных конструкторов нет.");
        }

        ////////////////////
        Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Наличие публинчых методов.");
        foreach (var method in Reflect.GetPublicMethods(typeof(ProgramDate)))
        {
            Console.WriteLine(method);
        }
        Console.WriteLine("Названия полей и свойств");
        foreach (var buf in Reflect.GetFieldsProps(typeof(ProgramDate))) {  Console.WriteLine(buf); }
        ///////////////////
        Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Реализация интерфейсов.");
        foreach (var inter in Reflect.GetImplIntrfs(typeof(CandMade)))
        {
            Console.WriteLine(inter);
        }
        ///////////////////
        Console.ReadLine();
        Console.Clear();
        Console.WriteLine("По искомому параметру");
        Type param = typeof(int);
        foreach (var methParam in Reflect.GetMethodsWithParams(typeof(CandMade), param))
        {
            Console.WriteLine(methParam);
        } 
        //////////////
        Console.WriteLine("Функция Invoke");
        //CandMade exmpl = new CandMade();
        First exmpl = new First();
        Reflect.Invoke(exmpl, "SetFirst", "../../../textFiles/Invoke.txt");
        Console.WriteLine($"{exmpl.Num1.ToString()} + {exmpl.Str1}");
        //////
        Console.WriteLine("Create()");
        var exmpl1 = Reflect.Create(typeof(CandMade));
        Console.WriteLine(exmpl1.ToString());
    }

}