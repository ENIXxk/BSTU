using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    public static void Main()
    {
        string[] arrayM = { "June", "July", "August", "September", "October", "Nowember", "December", "January", "February", "March", "April", "May" };
        Console.WriteLine("Введите количество символов n в месяце");
        int n = Int32.Parse(Console.ReadLine());
        IEnumerable<string> monthsWLng = from month in arrayM
                                         where month.Length == n
                                         select month;
        Console.WriteLine($"Месяцы с длинной {n}");
        foreach (var m in monthsWLng)
        {
            Console.WriteLine(m + ' ');
        }
        IEnumerable<string> monthsSumWint = from month in arrayM
                                            where month == "June" || month == "July" || month == "August" || month == "December" || month == "January" || month == "February"
                                            select month;
        Console.WriteLine("Зимние и летние месяца");
        foreach (var m in monthsSumWint)
        {
            Console.WriteLine(m + ' ');
        }
        IEnumerable<string> sortMonths =
            from month in arrayM
            orderby month
            select month;

        Console.WriteLine("Месяцы в алфавитном порядке:");
        foreach (var month in sortMonths)
        {
            Console.Write(month + " ");
        }
        IEnumerable<string> monthsWithU =
            from month in arrayM
            where month.Contains('u') && month.Length >= 4
            select month;

        Console.WriteLine("Месяцы, содержащие букву «u» и длиной не менее 4-х:");
        foreach (var month in monthsWithU)
        {
            Console.Write(month + " ");
        }
        List<ProgramDate> dates = new List<ProgramDate>();
        dates.Add(new ProgramDate(1, 1, 2020));
        dates.Add(new ProgramDate(14, 2, 2021));
        dates.Add(new ProgramDate(3, 3, 2022));
        dates.Add(new ProgramDate(25, 4, 2023));
        dates.Add(new ProgramDate(5, 5, 2024));
        dates.Add(new ProgramDate(30, 6, 2020));
        dates.Add(new ProgramDate(15, 7, 2021));
        dates.Add(new ProgramDate(22, 8, 2022));
        dates.Add(new ProgramDate(10, 9, 2023));
        dates.Add(new ProgramDate(20, 10, 2024));
        foreach (var date in dates)
        {
            Console.WriteLine(date);
        }
        ProgramDate.DisplayInfo();
        int targetYear = 2022;
        var datesInYear = from date in dates
                          where date.Year == targetYear
                          select date;

        Console.WriteLine($"Даты для года {targetYear}:");
        foreach (var date in datesInYear)
        {
            Console.WriteLine(date);
        }
        int targetMonth = 5;
        var datesInMonth = from date in dates
                           where date.Month == targetMonth
                           select date;

        Console.WriteLine($"Даты для месяца {targetMonth}:");
        foreach (var date in datesInMonth)
        {
            Console.WriteLine(date);
        }
        DateTime startDate = new DateTime(2021, 1, 1);
        DateTime endDate = new DateTime(2023, 12, 31);
        var countInRange = (from date in dates
                            let currentDate = new DateTime(date.Year, date.Month, date.Day)
                            where currentDate >= startDate && currentDate <= endDate
                            select date).Count();

        Console.WriteLine($"Количество дат в диапазоне с {startDate.ToShortDateString()} по {endDate.ToShortDateString()}: {countInRange}");
        var maxDate = (from date in dates
                       orderby new DateTime(date.Year, date.Month, date.Day) descending
                       select date).First();

        Console.WriteLine($"Максимальная дата: {maxDate}");
        int targetDay = 15;
        var firstDateForDay = (from date in dates
                               where date.Day == targetDay
                               select date).FirstOrDefault();

        Console.WriteLine($"Первая дата для дня {targetDay}: {firstDateForDay}");
        var sortedDates = from date in dates
                          orderby new DateTime(date.Year, date.Month, date.Day)
                          select date;

        Console.WriteLine("Упорядоченный список дат (хронологически):");
        foreach (var date in sortedDates)
        {
            Console.WriteLine(date);
        }
        var justSelect = from date in dates
                         where date.Year > 2020
                         group date by date.Month into groupD
                         orderby groupD.Key ascending
                         select new
                         {
                             Month = groupD.Key,
                             Count = groupD.Count(),
                             MaxDate = groupD.OrderByDescending(d => d.Day).FirstOrDefault(),
                             Dates = groupD.Select(d => d.ToString()).ToList()
                         };
        Console.WriteLine("Результаты сложного запроса:");
        foreach (var item in justSelect)
        {
            Console.WriteLine($"Месяц: {item.Month}, Количество дат: {item.Count}, Максимальная дата: {item.MaxDate}, Даты: {string.Join(", ", item.Dates)}");
        }
        var joinDates = new Dictionary<int, string>
        {
            {1, "Месяц1" },
            {2, "Месяц2" },
            {3, "Месяц3" },
            {4, "Месяц4" },
            {5, "Месяц5" }
        };
        var joinD = from date in dates
                    join joinMnth in joinDates on date.Month equals joinMnth.Key into dateJ
                    select new
                    {
                        Date = date,
                        Result = dateJ.Select(d => d.Value).ToList()
                    };
        Console.WriteLine("Результат выполнения join запроса");
        foreach (var buf in joinD)
        {
            Console.WriteLine($"{buf.Date.Day} {buf.Date.Month}({buf.Date.Year}), ID: {buf.Result.FirstOrDefault()}");
        }

    }
}