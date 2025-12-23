using BankAccountAPI.Models;
using System;

namespace BankAccountAPI.Builders
{
    public class BankAccountBuilder
    {
        private string _accountNumber;
        private decimal _balance;
        private string _accountHolderName;
        private string _accountType;
        private int _transactionCount = 100;
        private decimal _minTransactionAmount = -500;
        private decimal _maxTransactionAmount = 500;
        private bool _enableTransfers = true;

        public BankAccountBuilder WithAccountNumber(string accountNumber)
        {
            _accountNumber = accountNumber;
            return this;
        }

        public BankAccountBuilder WithBalance(decimal balance)
        {
            _balance = balance;
            return this;
        }

        public BankAccountBuilder WithAccountHolder(string accountHolderName)
        {
            _accountHolderName = accountHolderName;
            return this;
        }

        public BankAccountBuilder WithAccountType(string accountType)
        {
            _accountType = accountType;
            return this;
        }

        public BankAccountBuilder WithTransactionCount(int count)
        {
            _transactionCount = count;
            return this;
        }

        public BankAccountBuilder WithTransactionRange(decimal min, decimal max)
        {
            _minTransactionAmount = min;
            _maxTransactionAmount = max;
            return this;
        }

        public BankAccountBuilder EnableTransfers(bool enable = true)
        {
            _enableTransfers = enable;
            return this;
        }

        public BankAccount Build()
        {
            var account = new BankAccount
            {
                AccountNumber = _accountNumber ?? throw new InvalidOperationException("Account number is required"),
                Balance = _balance,
                AccountHolderName = _accountHolderName ?? throw new InvalidOperationException("Account holder name is required")
            };

            return account;
        }

        public BankAccount BuildWithTransactions(Random random = null)
        {
            var account = Build();
            random ??= new Random();

            for (int i = 0; i < _transactionCount; i++)
            {
                var transactionAmount = GenerateRandomTransaction(random);

                try
                {
                    if (transactionAmount >= 0)
                    {
                        account.Deposit(transactionAmount, "Credit");
                    }
                    else
                    {
                        account.Withdraw(-transactionAmount, "Debit");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Transaction failed for {account.AccountNumber}: {ex.Message}");
                }
            }

            return account;
        }

        private decimal GenerateRandomTransaction(Random random)
        {
            var range = _maxTransactionAmount - _minTransactionAmount;
            return Math.Round((decimal)(random.NextDouble() * (double)range + (double)_minTransactionAmount), 2);
        }

        public static BankAccountBuilder Create() => new BankAccountBuilder();
    }
}