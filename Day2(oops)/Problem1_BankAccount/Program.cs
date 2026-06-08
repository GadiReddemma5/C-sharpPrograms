using System;

abstract class Account
{
    public int AccountNumber { get; set; }
    public string CustomerName { get; set; }

    // Encapsulation
    protected double Balance;

    public Account(int accountNumber, string customerName, double balance)
    {
        AccountNumber = accountNumber;
        CustomerName = customerName;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    // Virtual Method for Polymorphism
    public virtual void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
        else
        {
            Console.WriteLine("Insufficient Balance");
        }
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Account: {AccountNumber}");
        Console.WriteLine($"Customer: {CustomerName}");
        Console.WriteLine($"Balance: {Balance}");
    }

    // Abstract Method
    public abstract void CalculateInterest();
}

// Savings Account
class SavingsAccount : Account
{
    public SavingsAccount(int accountNumber, string customerName, double balance)
        : base(accountNumber, customerName, balance)
    {
    }

    public override void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"Savings Account Withdrawal: {amount}");
        }
        else
        {
            Console.WriteLine("Insufficient Balance");
        }
    }

    public override void CalculateInterest()
    {
        double interest = Balance * 0.05; // 5% interest
        Balance += interest;

        Console.WriteLine($"\nInterest Added: {interest}");
        Console.WriteLine($"Updated Balance: {Balance}");
    }
}

// Current Account
class CurrentAccount : Account
{
    public CurrentAccount(int accountNumber, string customerName, double balance)
        : base(accountNumber, customerName, balance)
    {
    }

    public override void Withdraw(double amount)
    {
        // Allow overdraft up to 5000
        if (Balance - amount >= -5000)
        {
            Balance -= amount;
            Console.WriteLine($"Current Account Withdrawal: {amount}");
        }
        else
        {
            Console.WriteLine("Overdraft Limit Exceeded");
        }
    }

    public override void CalculateInterest()
    {
        Console.WriteLine("No Interest for Current Account");
    }
}

// Main Class
class Program
{
    static void Main()
    {
        Account acc = new SavingsAccount(101, "ReddyTulasi", 10000);

        acc.DisplayDetails();

        acc.CalculateInterest();
    }
}
