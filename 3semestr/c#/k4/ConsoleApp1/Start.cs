using System;
using System.Diagnostics;
using Exceptions;
public class Program
{
    public struct WeightInfo
    {
        public double Weight { get; set; }
        public WeightInfo(double weight)
        {
            Weight = weight;
        }
    }
    public enum Cand { ChocoCand, Cookie, Candy, Caramel }
    public static bool IsChoco(CandyBox candyBox) {
        foreach (var candy in candyBox.Candies){
            if (candy is ChocoCand) return true;
        }
        return false;
    }
    public static bool IsCookie(CandyBox candyBox)
    {
        foreach (var candy in candyBox.Candies)
        {
            Cookie cookie = candy as Cookie;
            if (cookie != null)
            {
                return true;
            }
        }
        return false;
    }
    static void Main()
    {
        try
        {
            Candy candyTemp = new Candy("Конфета БАЗА", 111);
            Console.WriteLine($"Создана конфета: {candyTemp.CandName} с идентификатором: {candyTemp.CandId}");
        }
        catch (InvalidNameException ex)
        {
            Console.WriteLine($"Ошибка при создании конфеты: {ex.Message}");
            return;
        }
        catch (InvalidIdException ex)
        {
            Console.WriteLine($"Ошибка при создании конфеты: {ex.Message}");
            return; 
        }

        Candy candy0 = new Candy("Конфета БАЗА", 111);
        candy0.SetValues(34, 4, 15, 13, "10 рублей", 25, 35.7);
        candy0.Consist = new List<string> { "Какао", "Молоко", "Загуститель", "Сахар", "Лимонная кислота", "Ореховая паста" };
        //candy0.PrintCand();

        Cookie cookie0 = new Cookie("Шоколадное печенье", 222);
        cookie0.SetValues(50, 3, 20, 30, "15 рублей", 20, 39.3);
        cookie0.Consist = new List<string> { "Мука", "Сахар", "Какао", "Масло", "Яйцо", "Разрыхлитель" };
        //cookie0.PrintCand();

        Caramel caramel0 = new Caramel("Карамелька", 333, "Соленая");
        caramel0.SetValues(100, 0, 5, 20, "20 рублей", 85, 20.2);
        caramel0.Consist = new List<string> { "Сахар", "Вода", "Лимонная кислота" };
        //caramel0.PrintCand();
        Console.Clear();
        caramel0.ToString();
        ChocoCand chocoCandy = new ChocoCand("Шоколадная конфета", 444);
        chocoCandy.SetValues(200, 5, 10, 25, "50 рублей", 23, 34.2);
        chocoCandy.Consist = new List<string> { "Шоколад", "Какао-порошок", "Сахар", "Орехи" };
        //chocoCandy.PrintCand();
        CandyBox candyBox0 = new CandyBox();
        List<CandMade> candiesAdd = new List<CandMade> {candy0, cookie0, caramel0, chocoCandy };
        candyBox0.AddCandy(candiesAdd);
        //candyBox0.RemoveCandy(111);
        Console.WriteLine(candyBox0.RemoveCandy(444));
        candyBox0.PrintAllCandies();
        Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Наличие шоколадной конфеты в коробке:");
        if (IsChoco(candyBox0)) Console.WriteLine("Шоколадная конфета в наличии");
        else Console.WriteLine("Шоколадной конфеты нет в наличии");
        Console.WriteLine("Наличие печенья в коробке:");
        if (IsCookie(candyBox0)) Console.WriteLine("Печенье в наличии");
        else Console.WriteLine("Печенья нет в наличии");
        Console.WriteLine("/////////////////////////");
        Console.ReadLine();
        Console.Clear();

        ICand[] candies = new ICand[] { candy0, cookie0, caramel0, chocoCandy };
        Printer printer = new Printer();
        foreach (var candy in candies)
        {
            printer.IAmPrinting(candy);
        }
        Candy candy1 = new Candy("dfdfdf", 001);
        Console.WriteLine(candy1.SomeMth());
        I2 candyI = candy1;
        Console.WriteLine(candyI.SomeMth());

        List<CandMade> presCandies = new List<CandMade> {candy0, caramel0, cookie0 };
        KidsPresent present0 = new KidsPresent(presCandies);

        ///->
        Console.WriteLine("Введите название подарка(не более 15 символов).");
        try
        {
            present0.GetName("1234567890");
            Console.WriteLine($"В подарке {present0.PresentName} есть:");
        }
        catch (NameTooLongException ex)
        {
            Console.Clear();
            Console.WriteLine($"Ошибка: {ex.Message}");
            return;
        }
        present0.GetName("123");
        ///<-

        Console.WriteLine($"В подарке есть:");
        present0.PrintAllCands();
        Console.ReadLine();
        Console.Clear();
        KidsPresentController controller = new KidsPresentController(present0);
        Console.WriteLine($"Вес подарка: {controller.GetWeight()}");
        Console.ReadLine();
        Console.Clear();

        ///->

        try
        {
            CandMade foundCandy = controller.FindCandie();
            Debug.Assert(foundCandy != null, "Ошибка: найденная конфета не должна быть null.");
            if (foundCandy != null)
            {
                Console.WriteLine($"Найдена конфета: {foundCandy.ToString()}");
            }
            else
            {
                Console.WriteLine("Конфета не найдена в заданном диапазоне.");
            }
        }
        catch (NullException expN) {
            Console.Clear();
            Console.WriteLine($"Исключение: {expN.Message}");
            Console.WriteLine($"Произошло в: {expN.TargetSite}");
            Console.WriteLine($"Стек вызовов: {expN.StackTrace}");
            return;
        }
        catch(ExceptionOutOfRng expO)
        {
            Console.Clear();
            Console.WriteLine($"Исключение: {expO.Message}");
            Console.WriteLine($"Произошло в: {expO.TargetSite}");
            Console.WriteLine($"Стек вызовов: {expO.StackTrace}");
            return;
        }
        finally
        {
            Console.WriteLine("Завершение операции поиска конфеты.");
        }
        ///<-

        Console.ReadLine();
        Console.Clear();
        controller.SortCandies();

        ///5->
        Console.Clear();
        try
        {
            MethodA();
        }
        catch (CustomException ex)
        {
            Console.WriteLine($"Обработано в Main: {ex.Message}");
        }
    }
    public static void MethodA()
    {
        try
        {
            MethodB();
        }
        catch (CustomException ex)
        {
            Console.WriteLine($"Обработано в MethodA: {ex.Message}");
            throw;
        }
    }

    public static void MethodB()
    {
        throw new CustomException("Ошибка в MethodB.");
    }
    ///<-
   
}

