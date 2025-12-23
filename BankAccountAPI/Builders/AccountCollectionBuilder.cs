using BankAccountAPI.Models;
using System.Collections.Generic;
using System;

namespace BankAccountAPI.Builders
{
    public class AccountCollectionBuilder
    {
        private readonly List<BankAccount> _accounts = new List<BankAccount>();
        private readonly Random _random = new Random();
        private readonly string[] _names = {
            "John Smith", "Maria Garcia", "Mohammed Khan", "Sophie Dubois", "Liam Johnson",
            "Emma Martinez", "Noah Lee", "Olivia Kim", "William Chen", "Ava Wang",
            "James Brown", "Isabella Nguyen", "Benjamin Wilson", "Mia Li", "Lucas Anderson",
            "Charlotte Liu", "Alexander Taylor", "Amelia Patel", "Daniel Garcia", "Sophia Kim"
        };
        private readonly string[] _accountTypes = {
            "Savings", "Checking", "Money Market", "Certificate of Deposit", "Retirement"
        };

        public AccountCollectionBuilder AddRandomAccounts(int count)
        {
            for (int i = 0; i < count; i++)
            {
                try
                {
                    var account = BankAccountBuilder.Create()
                        .WithAccountNumber($"Account {_accounts.Count + 1}")
                        .WithBalance(GenerateRandomBalance())
                        .WithAccountHolder(GetRandomName())
                        .WithAccountType(GetRandomAccountType())
                        .BuildWithTransactions(_random);

                    _accounts.Add(account);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to create account {i + 1}: {ex.Message}");
                }
            }

            return this;
        }

        public AccountCollectionBuilder AddCustomAccount(Action<BankAccountBuilder> configureAccount)
        {
            var builder = BankAccountBuilder.Create();
            configureAccount(builder);
            _accounts.Add(builder.Build());
            return this;
        }

        public AccountCollectionBuilder SimulateTransfers()
        {
            foreach (var fromAccount in _accounts)
            {
                foreach (var toAccount in _accounts)
                {
                    if (fromAccount == toAccount) continue;

                    try
                    {
                        var transferAmount = Math.Round((decimal)(_random.NextDouble() * (double)fromAccount.Balance * 0.1), 2);
                        if (transferAmount > fromAccount.Balance) continue;

                        fromAccount.Withdraw(transferAmount, "Transfer Out");
                        toAccount.Deposit(transferAmount, "Transfer In");

                        Console.WriteLine($"Transfer: {transferAmount:C} from {fromAccount.AccountNumber} to {toAccount.AccountNumber}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Transfer failed: {ex.Message}");
                    }
                }
            }

            return this;
        }

        public List<BankAccount> Build() => new List<BankAccount>(_accounts);

        private decimal GenerateRandomBalance() =>
            Math.Round((decimal)(_random.NextDouble() * 49990 + 10), 2);

        private string GetRandomName() =>
            _names[_random.Next(_names.Length)];

        private string GetRandomAccountType() =>
            _accountTypes[_random.Next(_accountTypes.Length)];

        public static AccountCollectionBuilder Create() => new AccountCollectionBuilder();
    }
}