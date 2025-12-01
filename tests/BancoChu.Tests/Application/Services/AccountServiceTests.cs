using System;
using System.Threading.Tasks;
using Xunit;
using BancoChu.Application.DTOs.Accounts;
using BancoChu.Application.Services;
using BancoChu.Domain.Entities;
using Moq;
using BancoChu.Domain.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using BancoChu.Domain.Enums;

namespace BancoChu.Tests.Application.Accounts
{
    public class AccountServiceTests
    {
        private readonly Mock<IAccountRepository> _accountRepositoryMock;
        private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
        private readonly Mock<ILogger<AccountService>> _loggerMock;
        private readonly AccountService _service;

        public AccountServiceTests()
        {
            _accountRepositoryMock = new Mock<IAccountRepository>();
            _transactionRepositoryMock = new Mock<ITransactionRepository>();
            _loggerMock = new Mock<ILogger<AccountService>>();

            _service = new AccountService(
                _accountRepositoryMock.Object,
                _transactionRepositoryMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateAccount()
        {
            var request = new CreateAccountRequest
            {
                HolderName = "Clarissa",
                Document = "12345678901",
                AccountNumber = "0001-01"
            };

            var response = await _service.CreateAsync(request);

            response.HolderName.Should().Be("Clarissa");
            _accountRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Account>()), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnAccount()
        {
            var account = new Account("Test", "123", "0001", 100);
            _accountRepositoryMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);

            var result = await _service.GetByIdAsync(account.Id);

            result.Should().NotBeNull();
            result!.Id.Should().Be(account.Id);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateHolderName()
        {
            var account = new Account("Old", "123", "0001", 50);
            _accountRepositoryMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);

            var request = new UpdateAccountRequest { HolderName = "New Name" };

            await _service.UpdateAsync(account.Id, request);

            account.HolderName.Should().Be("New Name");
            _accountRepositoryMock.Verify(r => r.UpdateAsync(account), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenDeleted()
        {
            var account = new Account("Test", "123", "0001", 10);
            _accountRepositoryMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);

            await _service.DeleteAsync(account.Id);

            _accountRepositoryMock.Verify(r => r.DeleteAsync(account), Times.Once);
        }

        [Fact]
        public async Task CreditAsync_ShouldIncreaseBalance_AndRegisterTransaction()
        {
            // Arrange
            var account = new Account("Test", "123", "0001", 100);
            _accountRepositoryMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);

            var request = new ManualCreditRequest
            {
                Amount = 50,
                AccountId = account.Id
            };

            // Act
            await _service.CreditAsync(request);

            // Assert saldo
            account.Balance.Should().Be(150);

            // Assert transação criada
            _transactionRepositoryMock.Verify(t =>
                t.AddAsync(It.Is<Transaction>(tr =>
                    tr.Amount == 50 &&
                    tr.Type == TransactionType.Credit &&
                    tr.Category == TransactionCategory.Manual
                )), Times.Once);
        }

        [Fact]
        public async Task DebitAsync_ShouldDecreaseBalance_AndRegisterTransaction()
        {
            // Arrange
            var account = new Account("Test", "123", "0001", 200);
            _accountRepositoryMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);

            var request = new ManualDebitRequest
            {
                Amount = 100,
                AccountId = account.Id
            };

            // Act
            await _service.DebitAsync(request);

            // Assert saldo
            account.Balance.Should().Be(100);

            // Assert transação criada
            _transactionRepositoryMock.Verify(t =>
                t.AddAsync(It.Is<Transaction>(tr =>
                    tr.Amount == 100 &&
                    tr.Type == TransactionType.Debit &&
                    tr.Category == TransactionCategory.Manual
                )), Times.Once);
        }

        [Fact]
        public async Task DebitAsync_ShouldThrow_WhenBalanceIsInsufficient()
        {
            var account = new Account("Test", "123", "0001", 10);
            _accountRepositoryMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);

            Func<Task> act = async () => await _service.DebitAsync(new ManualDebitRequest
            {
                Amount = 100,
                AccountId = account.Id
            });

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Insufficient funds.");
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrow_WhenAccountDoesNotExist()
        {
            var id = Guid.NewGuid();
            var request = new UpdateAccountRequest { HolderName = "New Name" };

            _accountRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Account)null);

            Func<Task> act = () => _service.UpdateAsync(id, request);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Account not found.");
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrow_WhenAccountNotFound()
        {
            var id = Guid.NewGuid();

            _accountRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Account)null);

            Func<Task> act = () => _service.DeleteAsync(id);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Account not found.");
        }
    }
}
