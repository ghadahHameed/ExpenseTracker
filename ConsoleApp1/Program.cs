using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ExpenseTracker
{
    class User
    {
        protected string name;
        protected double salary;

        public void SetName(string n) { name = n; }
        public void SetSalary(double s) { salary = s; }
        public double GetSalary() { return salary; }
    }

    class Transaction
    {
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public double Amount { get; set; }
        public string Category { get; set; }
        public string Type { get; set; } // Daily or Monthly

        public Transaction(DateTime date, string description, double amount, string category, string type)
        {
            Date = date;
            Description = description;
            Amount = amount;
            Category = category;
            Type = type;
        }
    }

    class ExpenseTracker : User
    {
        private List<Transaction> transactions = new List<Transaction>();
        private const string filePath = "ExpenseTracker.csv"; // Updated file name

        public ExpenseTracker()
        {
            LoadTransactions();
        }

        // Save transactions to a CSV file
        public void SaveTransactions()
        {
            try
            {
                using (var writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("Date,Description,Amount,Category,Type");
                    foreach (var transaction in transactions)
                    {
                        writer.WriteLine($"{transaction.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)},{transaction.Description},{transaction.Amount},{transaction.Category},{transaction.Type}");
                    }
                }
                Console.WriteLine("Transactions saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving transactions: " + ex.Message);
            }
        }

        // Load transactions from a CSV file
        public void LoadTransactions()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    using (var reader = new StreamReader(filePath))
                    {
                        transactions.Clear(); // Clear existing transactions
                        reader.ReadLine(); // Skip header line
                        while (!reader.EndOfStream)
                        {
                            var line = reader.ReadLine();
                            var values = line.Split(',');

                            transactions.Add(new Transaction(
                                DateTime.ParseExact(values[0], "dd/MM/yyyy", CultureInfo.InvariantCulture),
                                values[1],
                                double.Parse(values[2]),
                                values[3],
                                values[4]
                            ));
                        }
                    }
                    Console.WriteLine("Transactions loaded successfully.");
                }
                else
                {
                    Console.WriteLine("No previous transactions found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading transactions: " + ex.Message);
            }
        }

        public void AddExpense()
        {
            try
            {
                Console.WriteLine("Choose expense type: ");
                Console.WriteLine("1 - Daily Expense");
                Console.WriteLine("2 - Monthly Expense");
                int expenseTypeChoice = int.Parse(Console.ReadLine());
                string expenseType = (expenseTypeChoice == 1) ? "Daily" : "Monthly";

                // Input Gregorian date
                Console.Write("Enter Date (dd/MM/yyyy): ");
                DateTime date = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                Console.Write("Enter Description: ");
                string description = Console.ReadLine();

                Console.Write("Enter Amount: ");
                double amount = double.Parse(Console.ReadLine());

                Console.Write("Enter Category: ");
                string category = Console.ReadLine();

                transactions.Add(new Transaction(date, description, amount, category, expenseType));
                Console.WriteLine("Expense Added Successfully!");

                SaveTransactions(); // Save after adding a new expense
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter valid details.");
            }
        }

        public void ViewExpenses()
        {
            Console.WriteLine("\nExpense History:");
            if (transactions.Count == 0)
            {
                Console.WriteLine("No expenses found.");
            }
            else
            {
                foreach (var transaction in transactions)
                {
                    // Display date in Gregorian format explicitly
                    Console.WriteLine($"{transaction.Type} Expense - Date: {transaction.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}, Amount: {transaction.Amount}, Category: {transaction.Category}");
                }
            }
        }

        public void CalculateExpenses()
        {
            double totalDaily = 0, totalMonthly = 0;
            Console.WriteLine("\nDaily Expenses:");
            foreach (var transaction in transactions)
            {
                if (transaction.Type == "Daily")
                {
                    Console.WriteLine($"Date: {transaction.Date:dd/MM/yyyy}, Amount: {transaction.Amount}, Category: {transaction.Category}");
                    totalDaily += transaction.Amount;
                }
            }

            Console.WriteLine($"\nTotal Daily Expenses: {totalDaily}");

            Console.WriteLine("\nMonthly Expenses:");
            foreach (var transaction in transactions)
            {
                if (transaction.Type == "Monthly")
                {
                    Console.WriteLine($"Date: {transaction.Date:dd/MM/yyyy}, Amount: {transaction.Amount}, Category: {transaction.Category}");
                    totalMonthly += transaction.Amount;
                }
            }

            Console.WriteLine($"\nTotal Monthly Expenses: {totalMonthly}");

            double totalExpenses = totalDaily + totalMonthly;
            Console.WriteLine($"\nTotal Expenses: {totalExpenses}");

            double remainingSalary = GetSalary() - totalExpenses;
            Console.WriteLine($"Remaining Salary: {remainingSalary}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ExpenseTracker user = new ExpenseTracker();

            // Step 1: Get user details
            string name;
            while (true)
            {
                Console.Write("Enter your name: ");
                name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name) && !name.Any(char.IsDigit))
                {
                    user.SetName(name);
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid name! Please enter your real name.");
                }
            }

            double salary;
            while (true)
            {
                Console.Write("Enter your salary: ");
                if (double.TryParse(Console.ReadLine(), out salary))
                {
                    user.SetSalary(salary);
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid salary input! Please enter a valid number.");
                }
            }

            int choice;
            do
            {
                // Menu options
                Console.WriteLine("\n1 - Add Expense");
                Console.WriteLine("2 - View Expenses");
                Console.WriteLine("3 - Calculate Expenses (Budget)");
                Console.Write("Enter your choice: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        user.AddExpense();
                        break;
                    case 2:
                        user.ViewExpenses();
                        break;
                    case 3:
                        user.CalculateExpenses();
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            } while (choice != 0);
        }
    }
}

