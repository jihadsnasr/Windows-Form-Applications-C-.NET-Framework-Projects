using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace simple_bank
{

    class BankAccount
    {
        private string _accountHolder;
        private string _accountID;
        private double _balance;

        public BankAccount(string accountHolder, string accountID, double balance)
        {
            this._accountHolder = accountHolder;
            this._accountID = accountID;
            this._balance = balance;
        }

        public void Deposit(double value)
        {
            if (value > 0)
                _balance += value;
            
            else
                Console.WriteLine("invalid deposit value, can't be negative.");
        }

        public void Withdraw(double ammount)
        {
            if (ammount > 0 && ammount <= _balance)
            {
                Console.WriteLine($"You withdrew ${ammount}");
                _balance -= ammount;
            }
            else
                Console.WriteLine("Invalid ammount.");
        }
        public void DisplayAccountInfo()
        {
            Console.WriteLine($"account holder: {_accountHolder}");
            Console.WriteLine($"account ID: {_accountID}");
            Console.WriteLine($"account Balance: {_balance}");

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create two bank accounts
            BankAccount account1 = new BankAccount("ACC-001", "John Doe", 1000);
            BankAccount account2 = new BankAccount("ACC-002", "Jane Smith", 500);

            // Display initial state
            Console.WriteLine("Initial Account State:");
            account1.DisplayAccountInfo();
            account2.DisplayAccountInfo();

            // Test transactions on account1
            Console.WriteLine("Processing transactions for John Doe:");
            account1.Deposit(200);
            account1.Withdraw(150);
            account1.Withdraw(2000); // This should fail

            // Test transactions on account2  
            Console.WriteLine("\nProcessing transactions for Jane Smith:");
            account2.Deposit(100);
            account2.Withdraw(50);
            account2.Deposit(-50); // This should fail

            // Display final state
            Console.WriteLine("\nFinal Account State:");
            account1.DisplayAccountInfo();
            account2.DisplayAccountInfo();
        }
    }
}
