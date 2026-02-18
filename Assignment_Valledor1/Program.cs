// See https://aka.ms/new-console-template for more information

using System;

class Student
{
    private readonly string studentID;  
    private readonly string name;
    private readonly string course;

    public Student(string studentID, string name, string course)
    {
        this.studentID = studentID;
        this.name = name;
        this.course = course;
    }

    public void displayInfo()
    {
        Console.WriteLine($"Student ID: {studentID}");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Course: {course}");
        Console.WriteLine();
    }
}

class BankAccount
{
    private readonly string accountNumber;
    private readonly string accountHolder;
    private double balance;

    public BankAccount(string accountNumber, string accountHolder, double initialBalance)
    {
        this.accountNumber = accountNumber;
        this.accountHolder = accountHolder;
        this.balance = initialBalance;
    }

    public void deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be positive.");
            return;
        }

        balance += amount;
        Console.WriteLine("Deposit Successful!");
    }

    public void withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive.");
            return;
        }

        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal Successful!");
        }
        else
        {
            Console.WriteLine("Insufficient funds.");
        }
    }

    public void displayBalance()
    {
        Console.WriteLine($"Current Balance: {balance:0.00}");
    }
}

static class Program
{
    static void Main()
    {
        var student1 = new Student("2023001", "Maria Santos", "BS Computer Science");
        var student2 = new Student("2023002", "Juan Dela Cruz", "BS Information Technology");

        student1.displayInfo();
        student2.displayInfo();

        var account = new BankAccount("ACC12345", "Maria Santos", 3000.00);
        account.deposit(2000.00);   // prints "Deposit Successful!"
        account.withdraw(500.00);   // prints "Withdrawal Successful!"
        account.displayBalance();   // prints "Current Balance: 4500.00"
    }
}