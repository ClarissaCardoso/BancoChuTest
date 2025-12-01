using BancoChu.Application.DTOs.Statements;
using BancoChu.Application.Exceptions;
using BancoChu.Application.Interfaces;
using BancoChu.Domain.Enums;
using BancoChu.Domain.Repositories;

namespace BancoChu.Application.Services
{
    public class StatementService : IStatementService
    {
        private readonly IAccountRepository _accounts;
        private readonly ITransactionRepository _transactions;

        public StatementService(
            IAccountRepository accounts,
            ITransactionRepository transactions)
        {
            _accounts = accounts;
            _transactions = transactions;
        }

        public async Task<StatementResponse> GetAsync(GetStatementRequest request)
        {
            var account = await _accounts.GetByIdAsync(request.AccountId)
                ?? throw new HttpResponseException(404, "Account account not found.");

            var endDate = request.EndDate?.Date.AddDays(1).AddTicks(-1);

            var items = await _transactions.GetStatementAsync(
                request.AccountId,
                request.StartDate?.Date,
                endDate,
                request.Type,
                request.Page,
                request.PageSize);

            var totalCount = await _transactions.CountStatementAsync(
                request.AccountId,
                request.StartDate?.Date,
                endDate,
                request.Type);

            var openingBalance = await _transactions.GetBalanceBeforeAsync(
                request.AccountId,
                request.StartDate ?? DateTime.MinValue);

            var totalCredits = items
                .Where(t => t.Type == TransactionType.Credit)
                .Sum(t => t.Amount);

            var totalDebits = items
                .Where(t => t.Type == TransactionType.Debit)
                .Sum(t => t.Amount);

            var closingBalance = openingBalance + totalCredits - totalDebits;

            return new StatementResponse
            {
                AccountId = account.Id,
                HolderName = account.HolderName,
                OpeningBalance = openingBalance,
                ClosingBalance = closingBalance,
                TotalCredits = totalCredits,
                TotalDebits = totalDebits,
                TotalCount = totalCount,
                CurrentPage = request.Page,
                PageSize = request.PageSize,
                Transactions = items.Select(t => new StatementItemResponse
                {
                    TransactionId = t.Id,
                    Amount = t.Amount,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    Type = t.Type
                }).ToList()
            };
        }
    }
}
