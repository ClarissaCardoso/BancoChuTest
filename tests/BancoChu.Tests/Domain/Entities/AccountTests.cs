using BancoChu.Domain.Entities;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BancoChu.Tests.Domain.Entities
{
    public class AccountTests
    {
        [Fact]
        public void Credit_ShouldIncreaseBalance()
        {
            var account = new Account("Alice", "111", "0001", 100);

            account.Credit(50);

            account.Balance.Should().Be(150);
        }

        [Fact]
        public void Debit_ShouldDecreaseBalance()
        {
            var account = new Account("Alice", "111", "0001", 200);

            account.Debit(100);

            account.Balance.Should().Be(100);
        }

        [Fact]
        public void Debit_ShouldThrow_WhenInsufficientFunds()
        {
            var account = new Account("Alice", "111", "0001", 50);

            Action act = () => account.Debit(100);

            act.Should().Throw<Exception>()
                .WithMessage("Insufficient funds.");
        }

        [Fact]
        public void UpdateHolderName_ShouldUpdateName()
        {
            var account = new Account("Alice", "111", "0001", 100);

            account.UpdateHolderName("Maria");

            account.HolderName.Should().Be("Maria");
        }

        [Fact]
        public void Debit_WhenAmountGreaterThanBalance_ShouldThrow()
        {
            var acc = new Account("A", "000", "0001", 50);

            Assert.Throws<Exception>(() => acc.Debit(100));
        }
    }
}