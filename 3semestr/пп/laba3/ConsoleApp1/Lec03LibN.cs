using Lec03LibN;

namespace Lec03LibN
{
    public interface IBonus
    {
        float cost1hour { get; set; }
        float calc(
            float number_hours
            );
    }

    public interface IFactory
    {
        IBonus getA(
            float cost1hour
            );
        IBonus getB(
            float cost1hour,
            float x
            );
        IBonus getC(
            float cost1hour,
            float x,
            float y
            );
    }

    static public partial class Lec03LibN
    {
        static public IFactory getL1()
        {
            return new Level1();
        }
        static public IFactory getL2(
                                    float a
            )
        {
            return new Level2(a);
        }
        static public IFactory getL3(
                                    float a,
                                    float b)
        {
            return new Level3(a, b);
        }
    }

    public class Employee
    {
        public IBonus bonus { get; protected set; }
        public Employee(IBonus bonus)
        {
            this.bonus = bonus;
        }
        public float calcBonus(float number_hours)
        {
            return bonus.calc(number_hours);
        }
    }
    public class Level1 : IFactory
    {
        public IBonus getA(float cost1hour)
        {
            return new Levl1_1(cost1hour);
        }

        public IBonus getB(float cost1hour, float x)
        {
            return new Levl1_2(cost1hour, x);
        }

        public IBonus getC(float cost1hour, float x, float y)
        {
            return new Levl1_3(cost1hour, x, y);
        }
    }
    public class Level2 : IFactory
    {
        public float a { get; set; }
        public Level2(float a)
        {
            this.a = a;
        }
        public IBonus getA(float cost1hour)
        {
            return new Levl2_1(cost1hour, a);
        }

        public IBonus getB(float cost1hour, float x)
        {
            return new Levl2_2(cost1hour, x, a);
        }

        public IBonus getC(float cost1hour, float x, float y)
        {
            return new Levl2_3(cost1hour, x, y, a);
        }
    }
    public class Level3 : IFactory
    {
        public float a { get; set; }
        public float b { get; set; }
        public Level3(float a, float b)
        {
            this.a = a;
            this.b = b;
        }
        public IBonus getA(float cost1hour)
        {
            return new Levl3_1(cost1hour, a, b);
        }

        public IBonus getB(float cost1hour, float x)
        {
            return new Levl3_2(cost1hour, x, a, b);
        }

        public IBonus getC(float cost1hour, float x, float y)
        {
            return new Levl3_3(cost1hour, x, y, a, b);
        }
    }


    public class Levl1_1 : IBonus
    {
        public float cost1hour { get; set; }
        public Levl1_1(float cost1hour)
        {
            this.cost1hour = cost1hour;
        }
        public float calc(float number_hours)
        {
            return number_hours * cost1hour;
        }
    }
    public class Levl1_2 : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public Levl1_2(float cost1hour, float x)
        {
            this.cost1hour = cost1hour;
            this.x = x;
        }

        public float calc(float number_hours)
        {
            return number_hours * cost1hour * x;
        }
    }
    public class Levl1_3 : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float y { get; set; }
        public Levl1_3(float cost1hour, float x, float y)
        {
            this.cost1hour = cost1hour;
            this.x = x;
            this.y = y;
        }

        public float calc(float number_hours)
        {
            return number_hours * cost1hour * x + y;
        }
    }
    
    public class Levl2_1 : IBonus
    {
        public float cost1hour { get; set; }
        public float a { get; set; }
        public Levl2_1(float cost1hour, float a)
        {
            this.cost1hour = cost1hour;
            this.a = a;
        }
        public float calc(float number_hours)
        {
            return (number_hours + a) * cost1hour;
        }
    }
    public class Levl2_2 : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float a { get; set; }
        public Levl2_2(float cost1hour, float x, float a)
        {
            this.cost1hour = cost1hour;
            this.x = x;
            this.a = a;
        }

        public float calc(float number_hours)
        {
            return (number_hours + a) * cost1hour * x;
        }
    }
    public class Levl2_3 : IBonus
    {
        public float cost1hour { get; set; }
        public float x { get; set; }
        public float y { get; set; }
        public float a { get; set; }
        public Levl2_3(float cost1hour, float x, float y, float a)
        {
            this.cost1hour = cost1hour;
            this.x = x;
            this.y = y;
            this.a = a;
        }

        public float calc(float number_hours)
        {
            return (number_hours + a) * cost1hour * x + y;
        }
    }
}
public class Levl3_1 : IBonus
{
    public float cost1hour { get; set; }
    public float a { get; set; }
    public float b { get; set; }
    public Levl3_1(float cost1hour, float a, float b)
    {
        this.cost1hour = cost1hour;
        this.a = a;
        this.b = b;
    }
    public float calc(float number_hours)
    {
        return (number_hours + a) * (cost1hour + b);
    }
}
public class Levl3_2 : IBonus
{
    public float cost1hour { get; set; }
    public float x { get; set; }
    public float a { get; set; }
    public float b { get; set; }
    public Levl3_2(float cost1hour, float x, float a, float b)
    {
        this.cost1hour = cost1hour;
        this.x = x;
        this.a = a;
        this.b = b;
    }

    public float calc(float number_hours)
    {
        return (number_hours + a) * (cost1hour + b) * x;
    }
}
public class Levl3_3 : IBonus
{
    public float cost1hour { get; set; }
    public float x { get; set; }
    public float y { get; set; }
    public float a { get; set; }
    public float b { get; set; }
    public Levl3_3(float cost1hour, float x, float y, float a, float b)
    {
        this.cost1hour = cost1hour;
        this.x = x;
        this.y = y;
        this.a = a;
        this.b = b;
    }

    public float calc(float number_hours)
    {
        return (number_hours + a) * (cost1hour + b) * x + y;
    }
}