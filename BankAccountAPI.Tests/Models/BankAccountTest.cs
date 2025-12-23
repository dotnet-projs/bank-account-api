using System;
using NUnit.Framework;
using FluentAssertions;
using BankAccountAPI.Models;

namespace BankAccountAPI.Tests.Models
{
    public class BankAccountTest
    {
        [Test]
        public void Deposit_ShouldIncreaseBalance_WhenTransactionTypeIsAtmCredit()
        {
            // Arrange
            var account = new BankAccount();
            decimal depositAmount = 100.0m;

            // Act
            account.Deposit(depositAmount, "ATM Credit");

            // Assert
            account.Balance.Should().Be(depositAmount);
        }

        [Test]
        public void Deposit_ShouldIncreaseBalance_WhenTransactionTypeIsChequeCredit()
        {
            // Arrange
            var account = new BankAccount();
            decimal depositAmount = 100.0m;

            // Act
            account.Deposit(depositAmount, "Cheque Credit");

            // Assert
            account.Balance.Should().Be(depositAmount);
        }

        [Test]
        public void Deposit_ShouldThrowArgumentException_WhenTransactionTypeIsNotCredit()
        {
            // Arrange
            var account = new BankAccount();
            decimal depositAmount = 100.0m;

            // Act & Assert
            Action act = () => account.Deposit(depositAmount, "ATM Debit");
            act.Should().Throw<ArgumentException>().WithMessage("Transaction type must be Credit.");
        }

        [Test]
        public void Deposit_ShouldThrowArgumentException_WhenAmountIsNotPositive()
        {
            // Arrange
            var account = new BankAccount();
            decimal depositAmount = -100.0m;

            // Act & Assert
            Action act = () => account.Deposit(depositAmount, "ATM Credit");
            act.Should().Throw<ArgumentException>().WithMessage("Deposit amount must be positive.");
        }

        [Test]
        public void Withdraw_ShouldDecreaseBalance_WhenTransactionTypeIsAtmDebit()
        {
            // Arrange
            var account = new BankAccount();
            decimal depositAmount = 100.0m;
            decimal withdrawAmount = 50.0m;
            account.Deposit(depositAmount, "ATM Credit");

            // Act
            account.Withdraw(withdrawAmount, "ATM Debit");

            // Assert
            account.Balance.Should().Be(depositAmount - withdrawAmount);
        }

        [Test]
        public void Withdraw_ShouldDecreaseBalance_WhenTransactionTypeIsDirectDebit()
        {
            // Arrange
            var account = new BankAccount();
            decimal depositAmount = 100.0m;
            decimal withdrawAmount = 50.0m;
            account.Deposit(depositAmount, "ATM Credit");

            // Act
            account.Withdraw(withdrawAmount, "Direct Debit");

            // Assert
            account.Balance.Should().Be(depositAmount - withdrawAmount);
        }

        [Test]
        public void Withdraw_ShouldThrowArgumentException_WhenTransactionTypeIsNotDebit()
        {
            // Arrange
            var account = new BankAccount();
            decimal withdrawAmount = 50.0m;

            // Act & Assert
            Action act = () => account.Withdraw(withdrawAmount, "ATM Credit");
            act.Should().Throw<ArgumentException>().WithMessage("Transaction type must be Debit.");
        }

        [Test]
        public void Withdraw_ShouldThrowArgumentException_WhenAmountIsNotPositive()
        {
            // Arrange
            var account = new BankAccount();
            decimal withdrawAmount = -50.0m;

            // Act & Assert
            Action act = () => account.Withdraw(withdrawAmount, "ATM Debit");
            act.Should().Throw<ArgumentException>().WithMessage("Withdrawal amount must be positive.");
        }

        [Test]
        public void Withdraw_ShouldThrowInvalidOperationException_WhenInsufficientFunds()
        {
            // Arrange
            var account = new BankAccount();
            decimal withdrawAmount = 50.0m;

            // Act & Assert
            Action act = () => account.Withdraw(withdrawAmount, "ATM Debit");
            act.Should().Throw<InvalidOperationException>().WithMessage("Insufficient funds.");
        }

        [Test]
        public void Deposit_ShouldIncreaseBalanceMultipleTimes()
        {
            // Arrange
            var account = new BankAccount();
            decimal firstDeposit = 100.0m;
            decimal secondDeposit = 200.0m;

            // Act
            account.Deposit(firstDeposit, "Cheque Credit");
            account.Deposit(secondDeposit, "Cheque Credit");

            // Assert
            account.Balance.Should().Be(firstDeposit + secondDeposit);
        }

        [Test]
        public void Withdraw_ShouldThrowInvalidOperationException_WhenWithdrawMoreThanBalance()
        {
            // Arrange
            var account = new BankAccount();
            decimal depositAmount = 100.0m;
            decimal withdrawAmount = 150.0m;
            account.Deposit(depositAmount, "ATM Credit");

            // Act & Assert
            Action act = () => account.Withdraw(withdrawAmount, "ATM Debit");
            act.Should().Throw<InvalidOperationException>().WithMessage("Insufficient funds.");
        }

        [Test]
        public void Transfer_ShouldTransferFunds_WhenValidAmountAndSufficientBalance()
        {
            // Arrange
            var sourceAccount = new BankAccount();
            var destinationAccount = new BankAccount();
            sourceAccount.Deposit(1000.0m, "ATM Credit");
            destinationAccount.Deposit(500.0m, "ATM Credit");
            decimal transferAmount = 300.0m;

            // Act
            sourceAccount.Transfer(destinationAccount, transferAmount);

            // Assert
            sourceAccount.Balance.Should().Be(700.0m);
            destinationAccount.Balance.Should().Be(800.0m);
        }

        [Test]
        public void Transfer_ShouldThrowArgumentException_WhenAmountIsZero()
        {
            // Arrange
            var sourceAccount = new BankAccount();
            var destinationAccount = new BankAccount();
            sourceAccount.Deposit(1000.0m, "ATM Credit");
            decimal transferAmount = 0.0m;

            // Act & Assert
            Action act = () => sourceAccount.Transfer(destinationAccount, transferAmount);
            act.Should().Throw<ArgumentException>().WithMessage("Transfer amount must be positive.");
        }

        [Test]
        public void Transfer_ShouldThrowArgumentException_WhenAmountIsNegative()
        {
            // Arrange
            var sourceAccount = new BankAccount();
            var destinationAccount = new BankAccount();
            sourceAccount.Deposit(1000.0m, "ATM Credit");
            decimal transferAmount = -100.0m;

            // Act & Assert
            Action act = () => sourceAccount.Transfer(destinationAccount, transferAmount);
            act.Should().Throw<ArgumentException>().WithMessage("Transfer amount must be positive.");
        }

        [Test]
        public void Transfer_ShouldThrowInvalidOperationException_WhenInsufficientFunds()
        {
            // Arrange
            var sourceAccount = new BankAccount();
            var destinationAccount = new BankAccount();
            sourceAccount.Deposit(500.0m, "ATM Credit");
            decimal transferAmount = 600.0m;

            // Act & Assert
            Action act = () => sourceAccount.Transfer(destinationAccount, transferAmount);
            act.Should().Throw<InvalidOperationException>().WithMessage("Insufficient funds.");
        }

        [Test]
        public void Transfer_ShouldTransferEntireBalance_WhenAmountEqualsBalance()
        {
            // Arrange
            var sourceAccount = new BankAccount();
            var destinationAccount = new BankAccount();
            sourceAccount.Deposit(500.0m, "ATM Credit");
            destinationAccount.Deposit(200.0m, "ATM Credit");
            decimal transferAmount = 500.0m;

            // Act
            sourceAccount.Transfer(destinationAccount, transferAmount);

            // Assert
            sourceAccount.Balance.Should().Be(0.0m);
            destinationAccount.Balance.Should().Be(700.0m);
        }

        [Test]
        public void Transfer_ShouldWorkWithZeroDestinationBalance()
        {
            // Arrange
            var sourceAccount = new BankAccount();
            var destinationAccount = new BankAccount(); // Balance is 0
            sourceAccount.Deposit(300.0m, "ATM Credit");
            decimal transferAmount = 150.0m;

            // Act
            sourceAccount.Transfer(destinationAccount, transferAmount);

            // Assert
            sourceAccount.Balance.Should().Be(150.0m);
            destinationAccount.Balance.Should().Be(150.0m);
        }
    }
}