using System;
using REPO;
using DAL11;
using DAL11_JSON;

namespace Test_XX
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тест приложения Test_XX (Задание 4) ===\n");

            // MSSQL-репозиторий
            Console.WriteLine("----- Тестирование MSSQL-репозитория -----");
            using (IRepository repo = DAL11.Repository.Create())
            {
                try
                {
                    Console.WriteLine("\n--- Начало тестов для: MSSQL ---\n");

                    // Вывод
                    Console.WriteLine("Список WSRefs (до добавления):");
                    var mssqlWsRefs = repo.getAllWSRef();
                    mssqlWsRefs.ForEach(ws =>
                        Console.WriteLine($"WSRef: {ws.Id}, {ws.Url}, {ws.Description}"));

                    Console.WriteLine("\nСписок Comment (до добавления):");
                    repo.getAllComment().ForEach(c =>
                        Console.WriteLine($"Comment: {c.Id}, {c.Commtext}, {c.WSrefId}"));

                    // Добавление
                    var newWS = new WSRef
                    {
                        Url = "https://mssql-test.example",
                        Description = "MSSQL Test",
                        Plus = 0,
                        Minus = 0
                    };
                    bool wsAdded = repo.addWSRef(newWS);
                    Console.WriteLine(wsAdded ? "\nWSRef добавлен!" : "\nОшибка добавления WSRef!");
                    int attachToWSRefId = (mssqlWsRefs.Count > 0) ? mssqlWsRefs[0].Id : 1;
                    var newComment = new Comment
                    {
                        WSrefId = attachToWSRefId,
                        Commtext = "Тестовый комментарий для MSSQL",
                        Stamp = DateTime.Now
                    };
                    bool commAdded = repo.addComment(newComment);
                    Console.WriteLine(commAdded ? "Comment добавлен!" : "Ошибка добавления Comment!");

                    // Вывод 
                    Console.WriteLine("\nСписок WSRefs (после добавления):");
                    repo.getAllWSRef().ForEach(ws =>
                        Console.WriteLine($"WSRef: {ws.Id}, {ws.Url}, {ws.Description}"));

                    Console.WriteLine("\nСписок Comment (после добавления):");
                    repo.getAllComment().ForEach(c =>
                        Console.WriteLine($"Comment: {c.Id}, {c.Commtext}, {c.WSrefId}"));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в MSSQL-репозитории: {ex.Message}");
                }
            }

            // JSON-репозиторий
            Console.WriteLine("\n----- Тестирование JSON-репозитория -----");
            using (IRepository repo = DAL11_JSON.Repository.Create())
            {
                try
                {
                    Console.WriteLine("\n--- Начало тестов для: JSON ---\n");

                    // Вывод
                    Console.WriteLine("Список WSRefs (до добавления):");
                    var jsonWsRefs = repo.getAllWSRef();
                    jsonWsRefs.ForEach(ws =>
                        Console.WriteLine($"WSRef: {ws.Id}, {ws.Url}, {ws.Description}"));

                    Console.WriteLine("\nСписок Comment (до добавления):");
                    repo.getAllComment().ForEach(c =>
                        Console.WriteLine($"Comment: {c.Id}, {c.Commtext}, {c.WSrefId}"));

                    // Добавление
                    var newWS = new WSRef
                    {
                        Url = "https://json-test.example",
                        Description = "JSON Test",
                        Plus = 0,
                        Minus = 0
                    };
                    bool wsAdded = repo.addWSRef(newWS);
                    Console.WriteLine(wsAdded ? "\nWSRef добавлен!" : "\nОшибка добавления WSRef!");

                    int attachToWSRefId = (jsonWsRefs.Count > 0) ? jsonWsRefs[0].Id : 1;
                    var newComment = new Comment
                    {
                        WSrefId = attachToWSRefId,
                        Commtext = "Тестовый комментарий для JSON",
                        Stamp = DateTime.Now
                    };
                    bool commAdded = repo.addComment(newComment);
                    Console.WriteLine(commAdded ? "Comment добавлен!" : "Ошибка добавления Comment!");

                    // Вывод
                    Console.WriteLine("\nСписок WSRefs (после добавления):");
                    repo.getAllWSRef().ForEach(ws =>
                        Console.WriteLine($"WSRef: {ws.Id}, {ws.Url}, {ws.Description}"));

                    Console.WriteLine("\nСписок Comment (после добавления):");
                    repo.getAllComment().ForEach(c =>
                        Console.WriteLine($"Comment: {c.Id}, {c.Commtext}, {c.WSrefId}"));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в JSON-репозитории: {ex.Message}");
                }
            }

            Console.WriteLine("\n=== Завершено. Нажмите Enter... ===");
            Console.ReadLine();
        }
    }
}