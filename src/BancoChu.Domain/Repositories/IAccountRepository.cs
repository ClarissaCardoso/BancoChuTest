using BancoChu.Domain.Entities;

namespace BancoChu.Domain.Repositories
{
    public interface IAccountRepository
    {
        Task AddAsync(Account account);
        Task UpdateAsync(Account account);
        Task<Account?> GetByIdAsync(Guid id);
        Task<Account?> GetByDocumentAsync(string document);
        Task<Account?> GetByAccountNumberAsync(string accountNumber);
        Task<IEnumerable<Account>> GetAllAsync();
        Task DeleteAsync(Account account);
    }
}