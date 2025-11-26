using System;

public class BankAccount
{
    private string accountNumber;
    private double balance;

    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
        }
    }

    public BankAccount(string accNo, double startingBalance)
    {
        accountNumber = accNo;

        if (startingBalance > 0)
            balance = startingBalance;
        else
            Console.WriteLine("Starting balance must be greater than zero.");
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
            balance += amount;
        else
            Console.WriteLine("Deposit must be a positive amount.");
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
            balance -= amount;
        else
            Console.WriteLine("Invalid amount or insufficient balance.");
    }
}
