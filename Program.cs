using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var account = new BankAccount(balance: 1000);
            Thread[] atms = new Thread[5];

            Console.OutputEncoding = Encoding.UTF8;

            for (int i = 0; i < atms.Length; i++)
            {
                int id = i + 1;
                int amount = 400;
                atms[i] = new Thread(() =>
                {
                    if (account.Withdraw(amount, out int newBalance))
                    {
                        Console.WriteLine($"ATM [{id}] new balance: {newBalance}");
                    }
                    else
                    {
                        Console.WriteLine($"ATM [{id}] insufficient ${amount} funds: (balance: {account.Balance})");
                    }
                })
                {
                    Name = $"Client [{id}]"
                };

                atms[i].Start();
            }

            for (int i = 0; i < atms.Length; i++) atms[i].Join();
        }
    }
}

public class BankAccount
{
    private readonly object locker = new object();
    public int Balance { get; private set; }
    public BankAccount(int balance) => Balance = balance;

    public bool Withdraw(int amount, out int newBalance)
    {
        bool taken = false;
        try
        {
            Monitor.Enter(locker, ref taken);
            if (Balance >= amount)
            {
                Balance -= amount;
                newBalance = Balance;
                return true;
            }
            newBalance = Balance;
            return false;
        }
        finally
        {
            if (taken) Monitor.Exit(locker);
        }
    }
}



