using BancoChu.Domain.Entities;
using BancoChu.Domain.Enums;

namespace BancoChu.Domain.Repositories
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction transaction);

        Task<IEnumerable<Transaction>> GetByAccountAsync(
            Guid accountId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            TransactionType? type = null,
            int page = 1,
            int pageSize = 20
        );

        Task<int> CountByAccountAsync(
            Guid accountId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            TransactionType? type = null
        );

        Task<List<Transaction>> GetStatementAsync(Guid accountId, DateTime? startDate, DateTime? endDate);
        Task<List<Transaction>> GetStatementAsync(Guid accountId, DateTime? startDate, DateTime? endDate, TransactionType? type, int page, int pageSize);
        
        Task<decimal> GetBalanceBeforeAsync(Guid accountId, DateTime startDate);

        Task<int> CountStatementAsync(Guid accountId, DateTime? startDate, DateTime? endDate, TransactionType? type);
    }
}