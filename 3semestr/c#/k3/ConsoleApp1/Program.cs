using System;
using System.Text.RegularExpressions;

public class Matrix
{
    private int[,] info;
    public int rows;
    public int cols;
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
        info = new int[rows, cols];
        ProjectProduction = production;
        ProjectDeveloper = developer;
    }

    public int this[int i, int j]
    {
        get => info[i, j];
        set => info[i, j] = value;
    }

    public static Matrix operator +(Matrix a, Matrix b)
    {
        if (a.rows != b.rows || a.cols != b.cols)
            throw new InvalidOperationException("Матрицы должны иметь одинаковые размеры.");

        Matrix result = new Matrix(a.rows, a.cols, a.ProjectProduction, a.ProjectDeveloper);
        for (int i = 0; i < a.rows; i++)
            for (int j = 0; j < a.cols; j++)
                result[i, j] = a[i, j] + b[i, j];

        return result;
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

    public static bool operator >(Matrix a, Matrix b)
    {
        return a.Mod() > b.Mod();
    }

    public static bool operator <(Matrix a, Matrix b)
    {
        return a.Mod() < b.Mod();
    }

    public static Matrix operator *(Matrix a, Matrix b)
    {
        for (int i = 0; i < b.rows; i++)
            for (int j = 0; j < b.cols; j++)
                a[i, j] = b[i, j];
        return a;
    }

    public int Mod()
    {
        int sum = 0;
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                sum += Math.Abs(info[i, j]);
        return sum;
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
        mtrx1[0, 0] = 1;
        mtrx1[0, 1] = 2;
        mtrx1[1, 0] = 3;
        mtrx1[1, 1] = 4;

        Console.WriteLine("Производство: " + mtrx1.ProjectProduction);
        Console.WriteLine("Разработчик: " + mtrx1.ProjectDeveloper);

        Matrix mtrx2 = new Matrix(2, 2, production, developer);
        mtrx2[0, 0] = 5;
        mtrx2[0, 1] = 6;
        mtrx2[1, 0] = 7;
        mtrx2[1, 1] = 8;

        Matrix sum = mtrx1 + mtrx2;
        Console.WriteLine("Сумма матриц:");
        sum.Print();

        Matrix mtrxdelrow = mtrx1 - 1;
        Console.WriteLine("Матрица без указанной строки:");
        mtrxdelrow.Print();

        Console.WriteLine("Сравнение матриц по модулю: " + (mtrx1 > mtrx2));
        Console.WriteLine("Сумма главной диагонали матрицы mtrx1: " + mtrx1.SumMainDiagonal());
        string Num = "kdfhdkjjf 1111 AB 5 fd df";

        Console.WriteLine(Num.FindCarNumber());
    }
}