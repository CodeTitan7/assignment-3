// 8. Banking Transaction Processor-Devanarayan

// Scenario

// A bank processes

// Deposit

// Withdrawal

// Transfer

// Requirements

// Use Generics for repository.

// Whenever transaction happens,

// notify

// Customer

// Audit Team

// Fraud Detection

// Use LINQ

// Largest transaction

// Transactions today

// Accounts below minimum balance

// Store transactions asynchronously.

// Dispose file writer.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

class Account
{
    public string Acc_no { get; }
    public string Name { get; }
    public string Pin;
    public double Balance { get; private set; }

    public Account(string name, string acc_no)
    {
        this.Name = name;
        this.Acc_no = acc_no;
    }

    public void SetPin(string acc_no, string pin)
    {
        if (acc_no == this.Acc_no)
        {
            this.Pin = pin;
        }
        else
        {
            Console.WriteLine("Incorrect account number");
        }
    }

    public void Deposit(double money)
    {
        if (money <= 0) return;
        this.Balance += money;
    }

    public double Withdrawal(string pin, double money)
    {
        if (pin == this.Pin)
        {
            if (money > this.Balance)
            {
                Console.WriteLine("Insufficient Balance");
                return 0;
            }
            this.Balance -= money;
            return money;
        }
        Console.WriteLine("Incorrect Pin");
        return 0;
    }

    public void Transfer(Account receiver, double money)
    {
        if (money > this.Balance)
        {
            Console.WriteLine("Insufficient Balance");
            return;
        }
        this.Balance -= money;
        receiver.Deposit(money);
    }
}

class Transaction
{
    public string AccNo { get; set; }
    public string Type { get; set; }
    public double Amount { get; set; }
    public DateTime Date { get; set; }
}

class Repository<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public List<T> GetAll()
    {
        return items;
    }
}

class BankService : IDisposable
{
    private Repository<Account> accountRepo = new Repository<Account>();
    private Repository<Transaction> transactionRepo = new Repository<Transaction>();
    private StreamWriter fileWriter;
    private double minimumBalance = 500;

    public BankService(string filePath)
    {
        fileWriter = new StreamWriter(filePath, true);
    }

    public void AddAccount(Account acc)
    {
        accountRepo.Add(acc);
    }

    private void NotifyCustomer(Transaction t)
    {
        Console.WriteLine($"Customer Notify: {t.Type} of {t.Amount} on Acc {t.AccNo}");
    }

    private void NotifyAuditTeam(Transaction t)
    {
        Console.WriteLine($"Audit Notify: {t.Type} of {t.Amount} on Acc {t.AccNo}");
    }

    private void NotifyFraudDetection(Transaction t)
    {
        if (t.Amount > 100000)
        {
            Console.WriteLine($"Fraud Alert: Large {t.Type} of {t.Amount} on Acc {t.AccNo}");
        }
    }

    private void Notify(Transaction t)
    {
        NotifyCustomer(t);
        NotifyAuditTeam(t);
        NotifyFraudDetection(t);
    }

    public async Task Deposit(Account acc, double money)
    {
        acc.Deposit(money);
        var t = new Transaction { AccNo = acc.Acc_no, Type = "Deposit", Amount = money, Date = DateTime.Now };
        transactionRepo.Add(t);
        Notify(t);
        await StoreTransactionAsync(t);
    }

    public async Task Withdraw(Account acc, string pin, double money)
    {
        double withdrawn = acc.Withdrawal(pin, money);
        if (withdrawn > 0)
        {
            var t = new Transaction { AccNo = acc.Acc_no, Type = "Withdrawal", Amount = withdrawn, Date = DateTime.Now };
            transactionRepo.Add(t);
            Notify(t);
            await StoreTransactionAsync(t);
        }
    }

    public async Task Transfer(Account sender, Account receiver, double money)
    {
        double before = sender.Balance;
        sender.Transfer(receiver, money);
        if (sender.Balance < before)
        {
            var t = new Transaction { AccNo = sender.Acc_no, Type = "Transfer", Amount = money, Date = DateTime.Now };
            transactionRepo.Add(t);
            Notify(t);
            await StoreTransactionAsync(t);
        }
    }

    private async Task StoreTransactionAsync(Transaction t)
    {
        string line = $"{t.Date},{t.AccNo},{t.Type},{t.Amount}";
        await fileWriter.WriteLineAsync(line);
        await fileWriter.FlushAsync();
    }

    public Transaction GetLargestTransaction()
    {
        return transactionRepo.GetAll().OrderByDescending(t => t.Amount).FirstOrDefault();
    }

    public List<Transaction> GetTransactionsToday()
    {
        return transactionRepo.GetAll().Where(t => t.Date.Date == DateTime.Today).ToList();
    }

    public List<Account> GetAccountsBelowMinimumBalance()
    {
        return accountRepo.GetAll().Where(a => a.Balance < minimumBalance).ToList();
    }

    public void Dispose()
    {
        fileWriter?.Dispose();
    }
}


class Program
{
    static async Task Main(string[] args)
    {
        using (BankService bankService = new BankService("transactions.txt"))
        {
            Account acc1 = new Account("Devanarayan", "AC001");
            Account acc2 = new Account("Arjun", "AC002");

            acc1.SetPin("AC001", "1234");
            acc2.SetPin("AC002", "5678");

            bankService.AddAccount(acc1);
            bankService.AddAccount(acc2);

            await bankService.Deposit(acc1, 1000);
            await bankService.Deposit(acc2, 200);

            await bankService.Withdraw(acc1, "1234", 300);

            await bankService.Transfer(acc1, acc2, 400);

            Transaction largest = bankService.GetLargestTransaction();
            if (largest != null)
            {
                Console.WriteLine($"Largest Transaction: {largest.Type} of {largest.Amount} on {largest.AccNo}");
            }

            List<Transaction> todayTransactions = bankService.GetTransactionsToday();
            Console.WriteLine("Transactions Today:");
            foreach (var t in todayTransactions)
            {
                Console.WriteLine($"{t.Date} - {t.Type} - {t.Amount} - {t.AccNo}");
            }

            List<Account> lowBalanceAccounts = bankService.GetAccountsBelowMinimumBalance();
            Console.WriteLine("Accounts Below Minimum Balance:");
            foreach (var acc in lowBalanceAccounts)
            {
                Console.WriteLine($"{acc.Acc_no} - {acc.Name} - {acc.Balance}");
            }
        }
    }
}
