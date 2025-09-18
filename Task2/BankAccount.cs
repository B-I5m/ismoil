using System;

class BankAccount
{
    public string Num { get; }
    private decimal balance;
    public BankAccount(string num, decimal initialBalance)
    {
        Num = num;
        balance = initialBalance;
    }
    public void Deposit(decimal nt)
    {
        if (nt <= 0)
        {
            Console.WriteLine("сума снятия должно быть плюсовым");
            return;
        }
        balance += nt;
    }

    public void Withdraw(decimal nt)
    {
        if (nt <= 0)
        {
            Console.WriteLine("сума снятия должно быть плюсовым");
            return;
        }
        if (nt > balance)
        {
            Console.WriteLine("Недостаточно средств!");
            return;
        }
        balance -= nt;
    }

    public void ShowBalance()
    {
        Console.WriteLine($"Баланс: {balance}");
    }
}
