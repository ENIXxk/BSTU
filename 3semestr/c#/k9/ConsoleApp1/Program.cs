using System.Collections.ObjectModel;
using System.Collections.Specialized;

public class Program
{
    public static void Main()

    {
        ObservableCollection<Automobile> automobObsv = new ObservableCollection<Automobile>();
        automobObsv.CollectionChanged += OnCollectionChanged;
        automobObsv.Add(new Automobile("Toyota", "Corolla", 2015));
        automobObsv.Add(new Automobile("Honda", "NSX", 2022));
        automobObsv.Add(new Automobile("Ford", "Raptor", 2010));
        automobObsv.Remove(automobObsv[2]);
        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        Console.ReadLine();
        Console.Clear();
        var collect = new AutomobileCol();

        collect.Add(new Automobile("Toyota", "Camry", 2020));
        collect.Add(new Automobile("Honda", "Civic", 2018));
        collect.Add(new Automobile("Ford", "Focus", 2019));

        Console.WriteLine("Автомобили в коллекции:");
        foreach (var car in collect)
        {
            Console.WriteLine(car);
        }

        var search = new Automobile("Honda", "Civic", 2018);
        Console.WriteLine($"Содержит ли коллекция {search}: {collect.Contains(search)}");
        collect.Remove(search);
        Console.WriteLine("После удаления Honda Civic:");
        foreach (var car in collect)
        {
            Console.WriteLine(car);
        }
        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        Console.ReadLine();
        Console.Clear();
        List<int> firstCol = new List<int> { 1, 2, 3, 4, 5, 6};
        Console.WriteLine("Вывод 1 коллекции: ");
        foreach (var num in firstCol)
        {
            Console.Write($"{num}  ");
        }Console.WriteLine();

        int n = 2;
        Console.WriteLine($"Удаление {n}:");
        firstCol.RemoveRange(0, n); 
        foreach(var num in firstCol)
        {
            Console.Write($"{num}  ");
        }
        Console.WriteLine();

        Console.WriteLine("Добавление элементов");
        firstCol.Add(11);
        firstCol.AddRange(new List<int> {5, 4, 3, 2, 1 });
        foreach(var num in firstCol)
        {
            Console.Write($"{num}  ");
        }
        Console.WriteLine();
            
        Dictionary<int, int> scndCol = new Dictionary<int, int>();
        Console.WriteLine("Заполнение второй коллекции первой");
        for(int i = 0; i < firstCol.Count; i++)
        {
            scndCol[i + 1] = i;
        }
        foreach(var num in scndCol)
        {
            Console.WriteLine($"Ключ:{num.Key} , Значение:{num.Value}");
        }

        int forSrch = 5;
        Console.WriteLine($"Поиск заданного значения в колекции:{forSrch}");
        var searchCol =  scndCol.FirstOrDefault(num => num.Value == forSrch);
        if (forSrch.Equals(default(KeyValuePair<int, int>)))
        {
            Console.WriteLine("Значение не найдено в второй коллекции.");
        }
        else
        {
            Console.WriteLine($"Значение найдено в коллекции. Ключ: {searchCol.Key}");
        }

    }
    private static void OnCollectionChanged(object it, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                foreach (Automobile newItem in e.NewItems)
                {
                    Console.WriteLine($"Добавлен автомобиль: {newItem}");
                }
                break;

            case NotifyCollectionChangedAction.Remove:
                foreach (Automobile oldItem in e.OldItems)
                {
                    Console.WriteLine($"Удален автомобиль: {oldItem}");
                }
                break;}
    }
}