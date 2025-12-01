using BancoChu.Application.DTOs.Transfers;
using BancoChu.Application.Interfaces;
using BancoChu.Application.Services;
using BancoChu.Domain.Entities;
using BancoChu.Domain.Repositories;
using FluentAssertions;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace BancoChu.Tests.Application.Services
{
    public class TransferServiceTests
    {
        private readonly Mock<IAccountRepository> _accountRepo;
        private readonly Mock<ITransactionRepository> _transactionRepo;
        private readonly Mock<IWorkingDayProvider> _calendar;
        private readonly TransferService _service;

        public TransferServiceTests()
        {
            _accountRepo = new Mock<IAccountRepository>();
            _transactionRepo = new Mock<ITransactionRepository>();
            _calendar = new Mock<IWorkingDayProvider>();

            _service = new TransferService(
                _accountRepo.Object,
                _transactionRepo.Object,
                _calendar.Object
            );
        }

        [Fact]
        public async Task CreateAsync_ShouldTransfer_WhenValid()
        {
            var source = new Account("Alice", "111", "0001", 1000);
            var target = new Account("Bob", "222", "0002", 500);

            _accountRepo.Setup(r => r.GetByIdAsync(source.Id)).ReturnsAsync(source);
            _accountRepo.Setup(r => r.GetByIdAsync(target.Id)).ReturnsAsync(target);
            _calendar.Setup(b => b.IsWorkingDayAsync(It.IsAny<DateTime>())).ReturnsAsync(true);

            var request = new CreateTransferRequest
            {
                SourceAccountId = source.Id,
                TargetAccountId = target.Id,
                Amount = 200
            };

            var result = await _service.CreateAsync(request);

            source.Balance.Should().Be(800);
            target.Balance.Should().Be(700);

            result.Amount.Should().Be(200);

            _transactionRepo.Verify(t => t.AddAsync(It.IsAny<BancoChu.Domain.Entities.Transaction>()), Times.Exactly(2));
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenInsufficientFunds()
        {
            var source = new Account("Alice", "111", "0001", 50);
            var target = new Account("Bob", "222", "0002", 500);

            _accountRepo.Setup(r => r.GetByIdAsync(source.Id)).ReturnsAsync(source);
            _accountRepo.Setup(r => r.GetByIdAsync(target.Id)).ReturnsAsync(target);
            _calendar.Setup(b => b.IsWorkingDayAsync(It.IsAny<DateTime>())).ReturnsAsync(true);

            var request = new CreateTransferRequest
            {
                SourceAccountId = source.Id,
                TargetAccountId = target.Id,
                Amount = 200
            };

            Func<Task> act = async () => await _service.CreateAsync(request);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Insufficient funds.");
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenSourceNotFound()
        {
            var req = new CreateTransferRequest
            {
                SourceAccountId = Guid.NewGuid(),
                TargetAccountId = Guid.NewGuid(),
                Amount = 100
            };

            _calendar.Setup(c => c.IsWorkingDayAsync(It.IsAny<DateTime>()))
                    .ReturnsAsync(true);

            _accountRepo.Setup(r => r.GetByIdAsync(req.SourceAccountId)).ReturnsAsync((Account)null);

            Func<Task> act = () => _service.CreateAsync(req);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Source account not found.");
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenTargetNotFound()
        {
            var src = new Account("A", "111", "0001", 500);

            _calendar.Setup(c => c.IsWorkingDayAsync(It.IsAny<DateTime>()))
                     .ReturnsAsync(true);
            _accountRepo.Setup(r => r.GetByIdAsync(src.Id)).ReturnsAsync(src);
            _accountRepo.Setup(r => r.GetByIdAsync(It.Is<Guid>(id => id != src.Id)))
                     .ReturnsAsync((Account)null);

            var req = new CreateTransferRequest
            {
                SourceAccountId = src.Id,
                TargetAccountId = Guid.NewGuid(),
                Amount = 100
            };

            Func<Task> act = () => _service.CreateAsync(req);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Target account not found.");
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenNonWorkingDay()
        {
            _calendar.Setup(c => c.IsWorkingDayAsync(It.IsAny<DateTime>()))
                     .ReturnsAsync(false);

            var src = new Account("A", "111", "0001", 500);
            var tgt = new Account("B", "222", "0002", 300);

            _accountRepo.Setup(r => r.GetByIdAsync(src.Id)).ReturnsAsync(src);
            _accountRepo.Setup(r => r.GetByIdAsync(tgt.Id)).ReturnsAsync(tgt);

            var req = new CreateTransferRequest
            {
                SourceAccountId = src.Id,
                TargetAccountId = tgt.Id,
                Amount = 50
            };

            Func<Task> act = () => _service.CreateAsync(req);

            await act.Should().ThrowAsync<Exception>()
                .WithMessage("Transfers can only occur on working days.");
        }
    }
}