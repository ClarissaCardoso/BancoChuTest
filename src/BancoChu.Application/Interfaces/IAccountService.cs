using BancoChu.Application.DTOs.Accounts;

namespace BancoChu.Application.Interfaces;

public interface IAccountService
{
    Task<CreateAccountResponse> CreateAsync(CreateAccountRequest request);

    Task<AccountResponse?> GetByIdAsync(Guid id);

    Task<AccountResponse?> GetByDocumentAsync(string document);

    Task<AccountResponse?> GetByAccountNumberAsync(string accountNumber);

    Task<IEnumerable<AccountResponse>> GetAllAsync();

    Task UpdateAsync(Guid id, UpdateAccountRequest request);

    Task DeleteAsync(Guid id);

    Task<Guid> CreditAsync(ManualCreditRequest request);

    Task<Guid> DebitAsync(ManualDebitRequest request);
}