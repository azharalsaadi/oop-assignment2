using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_assignment2.Models
{
    internal class BankAccount
    {
        private int accountNumber;
        private double balance;
        private string owner;
        private static int totalAccounts = 0;

        public BankAccount(int accountNumber, string owner, double initialBalance)
        {
            AccountNumber = accountNumber;
            Owner = owner;
            Balance = initialBalance >= 0 ? initialBalance : 0;
            totalAccounts++;
        }
        public int AccountNumber
        {
            get { return accountNumber; }
            private set { accountNumber = value; }
        }
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value >= 0)
                    balance = value;
            }
        }
        public string Owner
        {
            get { return owner; }
            private set { owner = value; }
        }
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Deposited {amount:C}. New balance: {balance:C}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive.");
            }
        }
        public void withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew {amount:C}. New balance: {balance:C}");
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount.");
            }
        }
        public static void ShowTotalAccounts()
        {
            Console.WriteLine($"Total Bank Accounts Created: {totalAccounts}");
        }
        public void PrintAccountDetails()
        {

            Console.WriteLine("---------------------------");
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Owner: {Owner}");
            Console.WriteLine($"Balance: {Balance:C}");
            Console.WriteLine("---------------------------");
        }
    }
}
