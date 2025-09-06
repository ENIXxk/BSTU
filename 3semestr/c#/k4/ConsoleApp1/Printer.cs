public class Printer
{
    public void IAmPrinting(ICand someObj)
    {
        if (someObj != null)
        {
            Console.WriteLine(someObj.ToString());
        }
        else
        {
            Console.WriteLine("Объект не задан.");
        }
    }
}