using BancoChu.Application.DTOs.Accounts;
using BancoChu.Application.Exceptions;
using BancoChu.Application.Extensions;
using BancoChu.Application.Interfaces;
using BancoChu.Domain.Entities;
using BancoChu.Domain.Enums;
using BancoChu.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace BancoChu.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILogger<AccountService> _logger;

        public AccountService(IAccountRepository repository, ITransactionRepository transactionRepository, ILogger<AccountService> logger)
        {
            _accountRepository = repository;
            _transactionRepository = transactionRepository;
            _logger = logger;
        }

        public async Task<CreateAccountResponse> CreateAsync(CreateAccountRequest request)
        {
            var existing = await _accountRepository.GetByDocumentAsync(request.Document);
            if (existing is not null)
                throw new HttpResponseException(409, "Account already exists for this document.");

            var account = new Account(
                holderName: request.HolderName,
                document: request.Document.OnlyNumbers(),
                accountNumber: request.AccountNumber,
                balance: 0
            );

            await _accountRepository.AddAsync(account);

            return new CreateAccountResponse
            {
                Id = account.Id,
                HolderName = account.HolderName,
                Document = account.Document,
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                CreatedAt = account.CreatedAt
            };
        }

        public async Task<AccountResponse?> GetByIdAsync(Guid id)
        {
            var account = await _accountRepository.GetByIdAsync(id)
                ?? throw new HttpResponseException(404, "Account not found.");

            return Map(account);
        }

        public async Task<AccountResponse?> GetByDocumentAsync(string document)
        {
            var account = await _accountRepository.GetByDocumentAsync(document)
                ?? throw new HttpResponseException(404, "Account not found.");

            return Map(account);
        }

        public async Task<AccountResponse?> GetByAccountNumberAsync(string accountNumber)
        {
            var account = await _accountRepository.GetByAccountNumberAsync(accountNumber)
                ?? throw new HttpResponseException(404, "Account not found.");

            return Map(account);
        }

        public async Task<IEnumerable<AccountResponse>> GetAllAsync()
        {
            var accounts = await _accountRepository.GetAllAsync();
            if (!accounts.Any()) throw new HttpResponseException(404, "Account not found.");

            return accounts.Select(Map).ToList();
        }

        public async Task UpdateAsync(Guid id, UpdateAccountRequest request)
        {
            var account = await _accountRepository.GetByIdAsync(id)
                ?? throw new HttpResponseException(404, "Account not found.");

            account.UpdateHolderName(request.HolderName);

            await _accountRepository.UpdateAsync(account);
        }

        public async Task DeleteAsync(Guid id)
        {
            var account = await _accountRepository.GetByIdAsync(id)
                ?? throw new HttpResponseException(404, "Account not found.");

            try
            {
                await _accountRepository.DeleteAsync(account);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"Exception when attempting to delete an account. AccountId: {id}");
                throw new HttpResponseException(500, "Internal server error.");
            }
        }

        public async Task<Guid> CreditAsync(ManualCreditRequest request)
        {
            var account = await _accountRepository.GetByIdAsync(request.AccountId)
                ?? throw new HttpResponseException(404, "Account not found.");

            account.Credit(request.Amount);

            await _accountRepository.UpdateAsync(account);

            var transaction = new Transaction(
                sourceId: Guid.Empty, 
                targetId: account.Id,
                amount: request.Amount,
                type: TransactionType.Credit,
                category: TransactionCategory.Manual,
                description: "Manual credit operation"
            );

            await _transactionRepository.AddAsync(transaction);

            return transaction.Id;
        }

        public async Task<Guid> DebitAsync(ManualDebitRequest request)
        {
            var account = await _accountRepository.GetByIdAsync(request.AccountId)
                ?? throw new HttpResponseException(404, "Account not found.");

            if (account.Balance < request.Amount)
                throw new HttpResponseException(409, "Insufficient funds.");

            account.Debit(request.Amount);

            await _accountRepository.UpdateAsync(account);

            var transaction = new Transaction(
                sourceId: account.Id,
                targetId: Guid.Empty, 
                amount: request.Amount,
                type: TransactionType.Debit,
                category: TransactionCategory.Manual,
                description: "Manual debit operation"
            );

            await _transactionRepository.AddAsync(transaction);

            return transaction.Id;
        }

        private static AccountResponse Map(Account account)
        {
            return new AccountResponse
            {
                Id = account.Id,
                HolderName = account.HolderName,
                Document = account.Document,
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                CreatedAt = account.CreatedAt
            };
        }
    }
}