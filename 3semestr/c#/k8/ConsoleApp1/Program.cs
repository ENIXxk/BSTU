class Program
{
    static void Main()
    {
        EventHand manageEv = new EventHand();
        User user0 = new User(1000, 5000, "Alex", 3);
        User user1 = new User(3000, 4000, "Brian", 2);
        User user2 = new User(200, 10000, "Court", 10);
        manageEv.payHandler += user0.PayOff;
        manageEv.payHandler += user1.PayOff;
        manageEv.priorityHandler += user0.Scale;
        manageEv.priorityHandler += user2.Scale;
        Console.WriteLine("Объекты до изменения:");
        user0.Info();
        user1.Info();
        user2.Info();
        manageEv.PayOffTrigger(500, 1000);
        manageEv.PriorityTrigger(2);
        Console.WriteLine("После изменения:");
        user0.Info();
        user1.Info(); user2.Info();

        StringHandler strHand0 = new StringHandler();
        string strBuf;
        Console.WriteLine("Введите строку для изменения");
        strBuf = (string)Console.ReadLine();
        Func<string, string> processHandler = StringHandler.RmPunct;
        processHandler += StringHandler.StrToUpp;
        processHandler += StringHandler.AddPreSymb;
        processHandler += StringHandler.AddPostSymb;
        processHandler += StringHandler.RmSpaces;
        string result = strBuf;
        foreach (Func<string, string> handler in processHandler.GetInvocationList())
        {
            result = handler(result);
            Console.WriteLine($"После {handler.Method.Name}: {result}");
        }
        Console.WriteLine(result);
    }
}