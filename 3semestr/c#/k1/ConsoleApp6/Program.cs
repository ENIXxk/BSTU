using System;

class Program
{
    static void Main()
    {
        CallCheckedFunction();
        CallUncheckedFunction();
    }
    static void CallCheckedFunction()
    {
        try
        {
            checked
            {
                int maxValue = int.MaxValue;
                Console.WriteLine($"Максимальное значение в проверенном: {maxValue}");
                int overflowValue = maxValue + 1;
                Console.WriteLine($"Значение переполнения в проверенном: {overflowValue}");
            }
        }
        catch (OverflowException e)
        {
            Console.WriteLine($"Исключение проверенного: {e.Message}");
        }
    }

    static void CallUncheckedFunction()
    {
        unchecked
        {
            int maxValue = int.MaxValue;
            Console.WriteLine($"Максимальное значение в непроверенном: {maxValue}");
            int overflowValue = maxValue + 1;
            Console.WriteLine($"Значение переполнения в непроверенном: {overflowValue}");
        }
    }
}