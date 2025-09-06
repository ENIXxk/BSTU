using System;
using REPO;          // Подключаем интерфейс и классы WSRef/Comment
using DAL11;     // Подключаем репозиторий для MSSQL
using DAL11_JSON;     // Подключаем репозиторий для JSON

namespace Test_XX
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тест приложения Test_XX (Задание 4) ===\n");

            // 1) Тестируем реализацию DAL11
            Console.WriteLine("----- Тестирование MSSQL-репозитория -----");
            using (IRepository repo = DAL11.Repository.Create())
            {
                TestRepository(repo, "MSSQL");
            }

            // 2) Тестируем реализацию DAL11_JSON
            Console.WriteLine("\n----- Тестирование JSON-репозитория -----");
            using (IRepository repo = DAL11_JSON.Repository.Create())
            {
                TestRepository(repo, "JSON");
            }

            Console.WriteLine("\n=== Завершено. Нажмите Enter... ===");
            Console.ReadLine();
        }

        /// <summary>
        /// Общий метод тестирования (вывод всех WSRef, Comment, добавление, повторный вывод).
        /// </summary>
        static void TestRepository(IRepository repo, string repoName)
        {
            try
            {
                Console.WriteLine($"\n--- Начало тестов для: {repoName} ---\n");

                Console.WriteLine("Список WSRefs (до добавления):");
                var allWsRefs = repo.getAllWSRef();
                allWsRefs.ForEach(ws =>
                    Console.WriteLine($"WSRef: {ws.Id}, {ws.Url}, {ws.Description}, Plus={ws.Plus}, Minus={ws.Minus}")
                );

                Console.WriteLine("\nСписок Comment (до добавления):");
                var allComments = repo.getAllComment();
                allComments.ForEach(c =>
                    Console.WriteLine($"Comment: {c.Id}, {c.Commtext}, {c.Stamp}, WSrefId={c.WSrefId}")
                );

                // Добавляем новую запись WSRef
                var newWS = new WSRef
                {
                    Url = "https://example.org",
                    Description = $"{repoName} Test link",
                    Plus = 0,
                    Minus = 0
                };
                bool addWSOk = repo.addWSRef(newWS);
                Console.WriteLine(addWSOk
                    ? "\nДобавлен новый WSRef!"
                    : "\nОшибка добавления WSRef!");

                // Добавляем новый Comment
                // ВАЖНО: нужно знать, к какому WSRef привязать (например, Id=1, или берем последний, или ...)
                // Для наглядности возьмём Id=1, или берём первый, если есть
                int attachToWSRefId = (allWsRefs.Count > 0) ? allWsRefs[0].Id : 1;
                var newComment = new Comment
                {
                    WSrefId = attachToWSRefId,
                    Commtext = $"Test comment for {repoName}",
                    Stamp = DateTime.Now
                };
                bool addCommOk = repo.addComment(newComment);
                Console.WriteLine(addCommOk
                    ? "Добавлен новый Comment!"
                    : "Ошибка добавления Comment!");

                Console.WriteLine("\nСписок WSRefs (после добавления):");
                repo.getAllWSRef().ForEach(ws =>
                    Console.WriteLine($"WSRef: {ws.Id}, {ws.Url}, {ws.Description}, Plus={ws.Plus}, Minus={ws.Minus}")
                );

                Console.WriteLine("\nСписок Comment (после добавления):");
                repo.getAllComment().ForEach(c =>
                    Console.WriteLine($"Comment: {c.Id}, {c.Commtext}, {c.Stamp}, WSrefId={c.WSrefId}")
                );

                Console.WriteLine($"\n--- Завершение тестов для: {repoName} ---\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при работе с репозиторием {repoName}:\n{ex.Message}");
            }
        }
    }
}
