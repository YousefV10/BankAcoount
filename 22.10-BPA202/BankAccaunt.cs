using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22._10_BPA202
{
    internal class BankAccaunt
    {
        private string _accountNumber;
        private string _ownerName;
        private double _balance;
        private int _pin;

        // Constructor
        public BankAccaunt(string accountNumber, string ownerName, int pin, double balance)
        {
            _accountNumber = accountNumber;
            _ownerName = string.IsNullOrWhiteSpace(ownerName) ? throw new ArgumentException("Owner name cannot be empty") : ownerName;
            _pin = pin;
            _balance = balance < 0 ? 0 : balance; // If balance is negative, set it to 0
        }

        // Properties
        public string AccountNumber => _accountNumber; // init only

        public string OwnerName
        {
            get { return _ownerName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Owner name cannot be empty");
                _ownerName = value;
            }
        }

        public double Balance => _balance; // Read-only property

        public int Pin => _pin; // Private setter (Only modifiable inside class)

        // Methods
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                _balance += amount;
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
        }

        public void Withdraw(double amount, int pin)
        {
            if (pin != _pin)
            {
                Console.WriteLine("Incorrect PIN");
                return;
            }

            if (amount > _balance)
            {
                Console.WriteLine("Insufficient balance");
                return;
            }

            _balance -= amount;
            Console.WriteLine("Withdrawal successful!");
        }

        public void ChangePin(int oldPin, int newPin)
        {
            if (oldPin != _pin)
            {
                Console.WriteLine("Incorrect old PIN");
                return;
            }

            if (newPin == _pin)
            {
                Console.WriteLine("New PIN cannot be the same");
                return;
            }

            _pin = newPin;
            Console.WriteLine("PIN changed successfully");
        }

        // Bonus Method
        public void DisplayInfo()
        {
            Console.WriteLine($"Account Number: {_accountNumber}");
            Console.WriteLine($"Owner Name: {_ownerName}");
            Console.WriteLine($"Balance: {_balance:C}"); // Currency formatting
        }
    }
}
