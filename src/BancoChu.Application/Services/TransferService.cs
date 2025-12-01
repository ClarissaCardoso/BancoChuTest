using BancoChu.Application.DTOs.Transfers;
using BancoChu.Application.Interfaces;
using BancoChu.Domain.Repositories;
using System.Transactions;
using BancoChu.Domain.Enums;
using BancoChu.Application.Exceptions;
using BancoChu.Application.DTOs.Statements;

namespace BancoChu.Application.Services
{
    public class TransferService : ITransferService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IWorkingDayProvider _calendar;

        public TransferService(
            IAccountRepository accounts,
            ITransactionRepository transactions,
            IWorkingDayProvider calendar)
        {
            _accountRepository = accounts;
            _transactionRepository = transactions;
            _calendar = calendar;
        }

        public async Task<CreateTransferResponse> CreateAsync(CreateTransferRequest request)
        {
            bool isWorkingDay = await _calendar.IsWorkingDayAsync(DateTime.UtcNow);

            if (!isWorkingDay)
                throw new HttpResponseException(409, "Transfers can only occur on working days.");

            var source = await _accountRepository.GetByIdAsync(request.SourceAccountId)
                ?? throw new HttpResponseException(404, "Source account not found.");

            var target = await _accountRepository.GetByIdAsync(request.TargetAccountId)
                ?? throw new HttpResponseException(404, "Target account not found.");

            if (source.Balance < request.Amount)
                throw new HttpResponseException(409, "Insufficient funds.");

            source.Debit(request.Amount);
            target.Credit(request.Amount);

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _accountRepository.UpdateAsync(source);
            await _accountRepository.UpdateAsync(target);

            var transactionOut = new Domain.Entities.Transaction(
                source.Id,
                target.Id,
                request.Amount,
                TransactionType.Debit,
                TransactionCategory.Transfer,
                $"Transfer to account {target.AccountNumber}. AccountId: {target.Id}"
            );

            var transactionIn = new Domain.Entities.Transaction(
                source.Id,
                target.Id,
                request.Amount,
                TransactionType.Credit,
                TransactionCategory.Transfer,
                $"Transfer from account {source.AccountNumber}. AccountId: {source.Id}"
            );

            await _transactionRepository.AddAsync(transactionOut);
            await _transactionRepository.AddAsync(transactionIn);

            scope.Complete();

            return new CreateTransferResponse
            {
                OutgoingTransactionId = transactionOut.Id,
                IncomingTransactionId = transactionIn.Id,
                SourceAccountId = source.Id,
                TargetAccountId = target.Id,
                Amount = request.Amount,
                CreatedAt = transactionOut.CreatedAt
            };
        }

        public async Task<IReadOnlyList<Domain.Entities.Transaction>> GetAccountStatementAsync(GetStatementRequest request)
        {
            var account = await _accountRepository.GetByIdAsync(request.AccountId)
                ?? throw new HttpResponseException(404, "Account not found.");

            return await _transactionRepository.GetStatementAsync(
                request.AccountId,
                request.StartDate,
                request.EndDate
            );
        }
    }
}