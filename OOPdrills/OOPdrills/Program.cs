using System;

namespace OOPDrills
{
    // 1. Define the Blueprint (Class)
    public class BankAccount
    {
        // private data fields (internal state)
        private string _accountHolder;
        private double _balance;

        // Public Constructor (initializes the object)
        public BankAccount(string accountHolder, double initialBalance)
        {
            // 'this' keyword refers to the current object's fields
            this._accountHolder = accountHolder;

            // Apply a simple rule: balance cannot start negative
            if (initialBalance < 0)
            {
                this._balance = 0;
                Console.WriteLine("Initial balance was negative. Set to 0.");
            }
            else
            {
                this._balance = initialBalance;
            }
        }

        // 2. Public Methods to control behaviour
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                Console.WriteLine($"Deposited ${amount}. New balance: ${_balance}");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= _balance)
            {
                _balance -= amount;
                Console.WriteLine($"Withdrew ${amount}. New balance: ${_balance}");
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount.");
            }
        }

        // 3. Public Property to give *controlled* access to private data
        public string AccountHolder
        {
            get { return _accountHolder; }
            // No 'set' makes this read-only. You can't change the name.
        }

        // A property that does a calculation
        public double BalanceInEuros
        {
            get { return _balance * 0.85; } // Simple conversion
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Build an object using the 'new' crew and the constructor
            BankAccount myAccount = new BankAccount("John Doe", 1000);

            // Try to access directly - THIS WILL CAUSE AN ERROR. Uncomment to see.
            // myAccount._balance = 1000000; // CS0122: 'BankAccount._balance' is inaccessible due to its protection level

            // Use the public properties and methods instead
            Console.WriteLine($"Account Holder: {myAccount.AccountHolder}");
            Console.WriteLine($"Balance in Euros: €{myAccount.BalanceInEuros}");

            myAccount.Deposit(500);
            myAccount.Withdraw(200);
            myAccount.Withdraw(2000); // This should be invalid
        }
    }
}