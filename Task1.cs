using System;

namespace Task1Namespace // Added namespace
{
    public class BankAccount
    {
        private string _accountNumber;
        private double _balance;
        // ... (rest of the BankAccount code remains the same) ...
        public BankAccount(string accountNumber, double initialBalance = 0)
        {
            _accountNumber = accountNumber;
            _balance = initialBalance; 
        }
        public string AccountNumber
        {
            get { return _accountNumber; }
        }
        public double Balance
        {
            get { return _balance; }
            private set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Balance cannot be negative or zero.");
                }
                _balance = value;
            }
        }
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Error: Deposit amount must be positive. Attempted: {amount:C}");
                return;
            }
            _balance += amount;
            Console.WriteLine($"Deposited: {amount:C}. Current balance: {_balance:C}");
        }
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Error: Withdrawal amount must be positive. Attempted: {amount:C}");
                return;
            }
            if (amount > _balance)
            {
                Console.WriteLine($"Error: Insufficient funds for withdrawal of {amount:C}. Available: {_balance:C}");
                return;
            }
            _balance -= amount;
            Console.WriteLine($"Withdrew: {amount:C}. Remaining balance: {_balance:C}");
        }
    }
}