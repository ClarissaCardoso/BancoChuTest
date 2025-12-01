//using BancoChu.Domain.Entities;
//using BancoChu.Domain.Enums;
//using FluentAssertions;
//using System;
//using Xunit;

//namespace BancoChu.Tests.Domain.Entities
//{
//    public class TransactionTests
//    {
//        [Fact]
//        public void Constructor_ShouldCreateTransaction()
//        {
//            var transaction = new Transaction(
//                Guid.NewGuid(),
//                Guid.NewGuid(),
//                100,
//                TransactionType.Debit,
//                TransactionCategory.
//                "Test transfer"
//            );

//            transaction.Amount.Should().Be(100);
//            transaction.Type.Should().Be(TransactionType.TransferOut);
//            transaction.Description.Should().Be("Test transfer");
//            transaction.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
//        }

//        [Fact]
//        public void Constructor_ShouldThrow_WhenAmountInvalid()
//        {
//            Action act = () => new Transaction(
//                Guid.NewGuid(),
//                Guid.NewGuid(),
//                0,
//                TransactionType.Credit,
//                TransactionCategory.Transfer,
//                "Invalid"
//            );

//            act.Should().Throw<Exception>()
//                .WithMessage("Transaction amount must be greater than zero.");
//        }
//    }
//}
