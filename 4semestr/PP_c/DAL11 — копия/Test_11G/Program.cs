using System;
using GREPO;
using DALMSQLXG;
using DALJSONXG;

namespace Test_11G
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тест приложения Test_11G (GREPO) ===\n");

            Console.WriteLine("----- Тестирование MSSQLXG-репозитория -----");
            using (DALMSQLXG.IRepository repo = new DALMSQLXG.Repository())
            {
                try
                {
                    Console.WriteLine("\n--- Начало тестов для: MSSQLXG ---\n");

                    Console.WriteLine("Список WSRefs (до добавления):");
                    var wsList = repo.getAllWSRef();
                    wsList.ForEach(ws => Console.WriteLine($"WSRef: {ws.Id}, {ws.Url}, {ws.Description}, Plus={ws.Plus}, Minus={ws.Minus}"));

                    Console.WriteLine("\nСписок Comment (до добавления):");
                    var commList = repo.getAllComment();
                    commList.ForEach(c => Console.WriteLine($"Comment: {c.Id}, {c.Commtext}, {c.Stamp}, WSrefId={c.WSrefId}"));
                    
                    var newWs = new DALMSQLXG.WSRef
                    {
                        Url = "https://example.org",
                        Description = "MSSQLXG Test link",
                        Plus = 0,
                        Minus = 0
                    };

                    bool wsOk = repo.addWSRef(newWs);
                    Console.WriteLine(wsOk ? "\nДобавлен новый WSRef!" : "\nОшибка добавления WSRef!");


                    var updatedWsRefs = repo.getAllWSRef();
                    int attachToWSRefId = updatedWsRefs[^1].Id;

                    var newComm = new DALMSQLXG.Comment
                    {
                        Commtext = "Test comment for MSSQLXG",
                        Stamp = DateTime.Now,
                        WSrefId = attachToWSRefId
                    };

                    bool commOk = repo.addComment(newComm);
                    Console.WriteLine(commOk ? "Добавлен новый Comment!" : "Ошибка добавления Comment!");                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в MSSQLXG-репозитории: {ex.Message}");
                }
            }

            Console.WriteLine("\n----- Тестирование JSONXG-репозитория -----");
            using (DALJSONXG.IRepository repo = new DALJSONXG.Repository())
            {
                try
                {
                    Console.WriteLine("\n--- Начало тестов для: JSONXG ---\n");

                    Console.WriteLine("Список WSRefs (до добавления):");
                    var wsList = repo.getAllWSRef();
                    wsList.ForEach(ws => Console.WriteLine($"WSRef: {ws.Id}, {ws.Url}, {ws.Description}, Plus={ws.Plus}, Minus={ws.Minus}"));

                    Console.WriteLine("\nСписок Comment (до добавления):");
                    var commList = repo.getAllComment();
                    commList.ForEach(c => Console.WriteLine($"Comment: {c.Id}, {c.Commtext}, {c.Stamp}, WSrefId={c.WSrefId}"));

                    var newWs = new DALJSONXG.WSRef
                    {
                        Url = "https://example.org",
                        Description = "JSONXG Test link",
                        Plus = 0,
                        Minus = 0
                    };

                    bool wsOk = repo.addWSRef(newWs);
                    Console.WriteLine(wsOk ? "\nДобавлен новый WSRef!" : "\nОшибка добавления WSRef!");


                    var updatedWsRefs = repo.getAllWSRef();
                    int attachToWSRefId = updatedWsRefs[updatedWsRefs.Count - 1].Id;

                    var newComm = new DALJSONXG.Comment
                    {
                        Commtext = "Test comment for JSONXG",
                        Stamp = DateTime.Now,
                        WSrefId = attachToWSRefId
                    };
                    var new1Comm = new DALJSONXG.Comment
                    {
                        Commtext = "1Test comment for JSONXG",
                        Stamp = DateTime.Now,
                        WSrefId = 2
                    };
                    bool comm1Ok = repo.addComment(new1Comm);
                    bool commOk = repo.addComment(newComm);
                    Console.WriteLine(commOk ? "Добавлен новый Comment!" : "Ошибка добавления Comment!");
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в JSONXG-репозитории: {ex.Message}");
                }
            }

            Console.WriteLine("\nЗавершено.");
            Console.ReadLine();
        }
    }
}
