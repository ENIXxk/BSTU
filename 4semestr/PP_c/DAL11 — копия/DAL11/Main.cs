/*using DAL11;
class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Init");

        Init.Execute();

        Console.WriteLine("Start");
        using (IRepository repo = Repository.Create())
        {
            repo.getAllWSRef().ForEach(wsRef =>
            {
                Console.WriteLine($"WSRefs: {wsRef.Id}: {wsRef.Url}, {wsRef.Description}, {wsRef.Minus}, {wsRef.Plus}");
            });

            repo.getAllComment().ForEach(comment =>
            {
                Console.WriteLine($"Comments {comment.Id}: {comment.Comtext}, {comment.Stamp}, {comment.WsrefId}");
            });

            if (repo.addWSRef(new WSRef() { Url = "https://www.belstu.by", Description = "БГТУ", Minus = 0, Plus = 0 })) Console.WriteLine("WSRefs: Add");
            else Console.WriteLine("WSRefs: Error Add");

            if (repo.addComment(new Comment() { WsrefId = 3, Comtext = "test", Stamp = DateTime.Now })) Console.WriteLine("Comments: Add");
            else Console.WriteLine("Comments: Error Add");

            Console.WriteLine("After addWSRef, addComment");

            repo.getAllWSRef().ForEach(wsRef =>
            {
                Console.WriteLine($"WSRefs: {wsRef.Id}: {wsRef.Url}, {wsRef.Description}, {wsRef.Minus}, {wsRef.Plus}");
            });

            repo.getAllComment().ForEach(comment =>
            {
                Console.WriteLine($"Comments {comment.Id}: {comment.Comtext}, {comment.Stamp}, {comment.WsrefId}");
            });

        }
        Console.WriteLine("Finish");
        Console.ReadLine();
    }
}*/