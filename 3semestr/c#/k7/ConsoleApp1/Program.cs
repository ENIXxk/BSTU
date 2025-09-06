using System;
using Exceptions;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json;

public class CollectionType<T> : Inter<T> where T : class
{
    public List<T> items = new List<T>();

    public void Add(T item)
    {
        try
        {
            if (item == null)
                throw new NullException("Элемент не может быть null.");

            items.Add(item);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при добавлении: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Попытка добавления завершена.");
        }
    }

    public void Remove(T item)
    {
        try
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Элемент не может быть null.");

            if (!items.Remove(item))
                throw new InvalidOperationException("Элемент не найден в коллекции.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при удалении: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Попытка удаления завершена.");
        }
    }

    public T View(int index)
    {
        if (index >= 0 && index < 10)
        {
            return items[index];
        }
        throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона.");
    }

    public void SaveToFile(string filePath) {
        var options = new JsonSerializerOptions() { WriteIndented = true, ReferenceHandler = ReferenceHandler.Preserve};
        string jsStr = JsonSerializer.Serialize(items, options);
        File.WriteAllText(filePath, jsStr);
        Console.WriteLine("Записано в файл");
    }
    public void LoadFromFile(string filePath)
    {
        var options = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.Preserve };
        string jsStr = File.ReadAllText(filePath);
        items = JsonSerializer.Deserialize<List<T>>(jsStr, options) ?? new List<T>();
        Console.WriteLine("Достали из файла");
    }
}

public class Matrix
{
    public Candy[,] info;
    public int rows;
    public int cols;
    public Matrix() { }
    public class Production
    {
        public int Id { get; set; }
        public string OrganizationName { get; set; }

        public Production(int id, string orgName)
        {
            Id = id;
            OrganizationName = orgName;
        }

        public override string ToString()
        {
            return $"{OrganizationName} (ID: {Id})";
        }
    }
    public class Developer
    {
        public string FullName { get; set; }
        public int Id { get; set; }
        public string Department { get; set; }

        public Developer(string fullName, int id, string department)
        {
            FullName = fullName;
            Id = id;
            Department = department;
        }

        public override string ToString()
        {
            return $"{FullName} (ID: {Id}, Department: {Department})";
        }
    }
    public Production ProjectProduction { get; private set; }
    public Developer ProjectDeveloper { get; private set; }

    public Matrix(int rows, int cols, Production production, Developer developer)
    {
        this.rows = rows;
        this.cols = cols;
        info = new Candy[rows, cols];
        ProjectProduction = production;
        ProjectDeveloper = developer;
    }

    public Candy this[int i, int j]
    {
        get => info[i, j];
        set => info[i, j] = value;
    }

    public static Matrix operator -(Matrix a, int str)
    {
        if (str < 0 || str >= a.rows)
            throw new IndexOutOfRangeException("Строка вне диапазона.");

        Matrix result = new Matrix(a.rows - 1, a.cols, a.ProjectProduction, a.ProjectDeveloper);
        for (int i = 0, r = 0; i < a.rows; i++)
        {
            if (i == str) continue;
            for (int j = 0; j < a.cols; j++)
                result[r, j] = a[i, j];
            r++;
        }
        return result;
    }

    public static Matrix operator *(Matrix a, Matrix b)
    {
        for (int i = 0; i < b.rows; i++)
            for (int j = 0; j < b.cols; j++)
                a[i, j] = b[i, j];
        return a;
    }
    public void Print()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(info[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }



}

public class Program
{
    public static void Main()
    {
        var production = new Matrix.Production(1, "TechCorp");
        var developer = new Matrix.Developer("Иванов Иван Иванович", 101, "Разработка");

        Matrix mtrx1 = new Matrix(2, 2, production, developer);
        Console.WriteLine("Производство: " + mtrx1.ProjectProduction);
        Console.WriteLine("Разработчик: " + mtrx1.ProjectDeveloper);

        mtrx1.Print();

        var collection = new CollectionType<Candy>();
        Candy candy1 = new Candy("Chocolate", 100);
        candy1.SetValues(100, 10, 20, 30, "34 roubles", 40, 53.5);
        Candy candy2 = new Candy("Gummy Bear", 50);
        candy2.SetValues(101, 11, 21, 31, "35 roubles", 41, 54.5);
        Candy candy3 = new Candy("Pchelka", 333);
        candy3.SetValues(102, 12, 22, 32, "36 roubles", 42, 55.5);
        collection.Add(candy1);
        collection.Add(candy2);
        collection.Add(candy3);
        collection.Remove(candy2);
        // Console.WriteLine(collection.View(1));
        //
        collection.SaveToFile("saveJs1.json");
        var collection1 = new CollectionType<Candy>();
        collection1.LoadFromFile("saveJs1.json");
        Console.WriteLine("данные из файла: ");
        foreach(var candy in collection1.items)
        {
            Console.WriteLine(candy.ToString());
        }
    }   
}
