using System;

public class User
{
    public int Balance { get; set; }
    public int Debt {  get; set; }
    public string UserName { get; set; }
    public double Priority {  get; set; }
    public User(int balance, int debt, string name, int priority) {
        Balance = balance;
        Debt = debt;
        UserName = name;
        Priority = priority;
    }
    public void PayOff(int pBalance, int lDebt)
    {
        Balance += pBalance;
        Debt -= lDebt;
        Console.WriteLine($"Погашение кредита на сумму: {lDebt}");
    }
    public void Scale(int param)
    {
        Priority /= param;
        Console.WriteLine($"Коэффицент приоритета пользователся изменен в {param} раз");
    }
    public void Info()
    {
        Console.WriteLine($"Пользователь {UserName}:");
        Console.WriteLine($"Баланс: {Balance}");
        Console.WriteLine($"Коэффицентр приоритета: {Priority}");
    }
}
public class EventHand
{
    public EventHand() { }
    public delegate void PayOffHandler(int balik, int off);
    public event PayOffHandler payHandler;
    public delegate void PriorityHandler(int param);
    public event PriorityHandler priorityHandler;
    public void PayOffTrigger(int balik, int off) {
        Console.WriteLine("Событие погашения кредита: ");
        payHandler?.Invoke(balik, off);
    }
    public void PriorityTrigger(int param)
    {
        Console.WriteLine("Событие изменения коэффицента приоритета:");
        priorityHandler?.Invoke(param);
    }
}
