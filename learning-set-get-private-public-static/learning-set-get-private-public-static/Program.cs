using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learning_set_get_private_public_static
{

    class BankAccount
    {
        private string _id;
        private decimal _balance;

        public BankAccount(string id)
        {
            _id = id;
        }

        public string ID
        {
            get { return _id; }
        }

        public decimal Balance
        {
            get { return _balance; }
        }

        public void Deposit(decimal ammount)
        {
            if (ammount > 0)
            {
                _balance += ammount;
            }

            else
                Console.WriteLine("invalid ammount for desposite.");

        }

        public void WithDraw(decimal amount)
        {
            if (amount > 0 && amount <= _balance)
            {
                _balance -= amount;
            }
            else
                Console.WriteLine($"Can't withdraw {amount} from {_balance} this ammount, balance insufficient.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)

        {

            BankAccount bankAccount = new BankAccount("1234");

            
            Console.WriteLine($"This id ({bankAccount.ID}) has ${bankAccount.Balance}");

            bankAccount.Deposit(1000);
            bankAccount.WithDraw(1100);

            Console.WriteLine(bankAccount.Balance);

        }
    }
}
