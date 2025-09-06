using System;
using System.Transactions;

public partial class ProgramDate
{
    private static int count = 0;
    private readonly int id; 
    private int day;
    private string wordMonth; 
    private int month; 
    private int year; 
    private string[] arrMonth = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентрября", "октября", "ноября", "декабря" };

    static ProgramDate()
    {
        Console.WriteLine("Инициализация класса при помощи статического конструктора.");
    }
    public ProgramDate()
    {
        id = ForID();
        count++;
    }

    private int ForID()
    {
        return new Random().Next(1, 1000);
    }
    public void TimeYearMonth()
    {
        while (true)
        {
            Console.WriteLine("Введите месяц вашей даты (число 1-12): ");
            if (int.TryParse(Console.ReadLine(), out month) && month > 0 && month < 13)
            {
                wordMonth = arrMonth[month - 1];
                Console.WriteLine("Месяц введен");
                break;
            }
            else
            {
                Console.WriteLine("Неприемлимое значение! Введите заново!");
            }
        }
    }

    public void TimeYearDay()
    {
        while (true)
        {
            Console.WriteLine("Введите день вашей даты (число): ");
            if (int.TryParse(Console.ReadLine(), out day) && day > 0 && day <= DateTime.DaysInMonth(year, month))
            {
                Console.WriteLine("День введен");
                break;
            }
            else
            {
                Console.WriteLine("Неприемлимое значение! Введите заново!");
            }
        }
    }

    public void TimeYearYear()
    {
        while (true)
        {
            Console.WriteLine("Введите год вашей даты (число): ");
            if (int.TryParse(Console.ReadLine(), out year) && year > 0 && year < 2025)
            {
                Console.WriteLine("Год введен.");
                break;
            }
            else
            {
                Console.WriteLine("Неприемлимое значение! Введите заново!");
            }
        }
    }

    private ProgramDate(int day, int month, int year) : this()
    {
        SetDate(day, month, year);
    } 

    public static ProgramDate ProgramDatep(int dayp, int monthp, int yearp)
    {
        return new ProgramDate(dayp, monthp, yearp);
    }


    public void SetDate(int day, int month, int year)
    {
        if (year < 1 || year > 2024)
        {
            Console.WriteLine("Год должен быть в пределах от 1 до 2024.");
            return;
        }

        if (month < 1 || month > 12)
        {
            Console.WriteLine("Месяц должен быть в пределах от 1 до 12.");
            return;
        }

        if (day < 1 || day > DateTime.DaysInMonth(year, month))
        {
            Console.WriteLine("Некорректный день для указанного месяца и года.");
            return;
        }

        this.day = day;
        this.month = month;
        this.year = year;
        wordMonth = arrMonth[month - 1];
    }

        public bool forPrint()
        {
            System.Console.WriteLine("Выберите метод вывода дат(1 - вывод с назавнием месяца, 2 - вывод даты в стандартном виде.)");
            while (true) {
                if (int.TryParse(Console.ReadLine(), out int format))
                {
                    if (format == 1) return true;
                    else if (format == 2) return false;
                    else Console.WriteLine("Введеное значение некорректно, введите заново.");
                }
                else Console.WriteLine("Введеное значение некорректно, введите заново.");
            }
        }

    public static void DisplayYear(ProgramDate[] dates, int year)
    {
        Console.WriteLine($"Список дат для года {year}:");
        foreach (var date in dates)
        {
            if (date.Year == year) Console.WriteLine($"{date.Day} {date.WordMonth} {date.Year}");
        }
    }
    public static void DisplayDay(ProgramDate[] dates, int day)
    {
        Console.WriteLine($"Список дат с числом {day}:");
        foreach (var date in dates)
        {
            if (date.Day == day) Console.WriteLine($"{date.Day} {date.WordMonth} {date.Year}");
        }
    }

    public override bool Equals(object obj)
    {
        if (obj is ProgramDate other) return (this.Day == other.Day && this.Month == other.Month && this.Year == other.Year);
        return false;
    }

    public override int GetHashCode()
    {
        return (Day, Month, Year).GetHashCode();
    }
    public override string ToString()
    {
        return $"{Day} {month}({WordMonth}) {Year}, ID: {Id}";
    }

    public int Day
    {
        get { return day; }
        set
        {
            if (value < 1 || value > DateTime.DaysInMonth(year, month))
            {
                Console.WriteLine("Некорректный день для указанного месяца и года.");
                return;
            }
            day = value;
        }
    }

    public int Month
    {
        get { return month; }
        set
        {
            if (value < 1 || value > 12)
            {
                Console.WriteLine("Месяц должен быть в пределах от 1 до 12.");
                return;
            }
            month = value;
            wordMonth = arrMonth[month - 1];
        }
    }

    public int Year
    {
        get { return year; }
        set
        {
            if (value < 1 || value > 2024)
            {
                Console.WriteLine("Год должен быть в пределах от 1 до 2024.");
                return;
            }
            year = value;
        }
    }

    public string WordMonth
    {
        get { return wordMonth; }
    }

    public static int Counter
    {
        get { return count; }
    }
    public int Id 
    {
        get { return id; }
    }

    public static void DisplayInfo()
    {
        Console.WriteLine("Количество созданных объектов: " + Counter);
    }


}
public class Program {
    public static void Main(string[] args)
    {
        Console.WriteLine("Введите количество дат: ");
        int quant = int.Parse(Console.ReadLine());
        ProgramDate[] dateArr = new ProgramDate[quant + 2];
        for (int i = 0; i < quant; i++)
        {
            dateArr[i] = new ProgramDate();
            dateArr[i].TimeYearMonth();
            dateArr[i].TimeYearYear();
            dateArr[i].TimeYearDay();
        }
        bool flagPrint = dateArr[0].forPrint();
        dateArr[quant] = new ProgramDate();
        dateArr[quant].SetDate(13, 10, 2000);
        dateArr[quant + 1] = ProgramDate.ProgramDatep(12, 12, 1912);
        int iteration = 1;
        if (flagPrint)
        {
            foreach (ProgramDate date1 in dateArr) { Console.WriteLine($"Введенная дата {iteration}: {date1.Day} {date1.WordMonth} {date1.Year} id: {date1.Id}"); iteration++; }
        }
        else
        {
            foreach (ProgramDate date1 in dateArr) { Console.WriteLine($"Введенная дата {iteration}: {date1.Day} {date1.Month} {date1.Year} id: {date1.Id}"); iteration++; }

        }
        ProgramDate.DisplayInfo();

        Console.WriteLine("Введите год для вывода дат:");
        int inputYear = int.Parse(Console.ReadLine());
        ProgramDate.DisplayYear(dateArr, inputYear);

        Console.WriteLine("Введите число для вывода дат:");
        int inputDay = int.Parse(Console.ReadLine());
        ProgramDate.DisplayDay(dateArr, inputDay);

        Console.WriteLine(dateArr[quant].ToString() + $", hash:{dateArr[quant].GetHashCode()}");

        var anonDate = new { Day = 1, Month = "января", Year = 2024 };
        Console.WriteLine($"Анонимный тип: {anonDate.Day} {anonDate.Month} {anonDate.Year}");
    }
}
