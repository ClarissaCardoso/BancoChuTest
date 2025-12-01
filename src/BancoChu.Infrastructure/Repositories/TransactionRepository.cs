using BancoChu.Domain.Entities;
using BancoChu.Domain.Enums;
using BancoChu.Domain.Repositories;
using BancoChu.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BancoChu.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;

        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Transaction>> GetByAccountAsync(
        Guid accountId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        TransactionType? type = null,
        int page = 1,
        int pageSize = 20)
        {
            var query = _context.Transactions
                .AsNoTracking()
                .Where(t =>
                    t.SourceAccountId == accountId ||
                    t.TargetAccountId == accountId);

            if (startDate.HasValue)
                query = query.Where(t => t.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.CreatedAt <= endDate.Value);

            if (type.HasValue)
                query = query.Where(t => t.Type == type.Value);

            query = query.OrderByDescending(t => t.CreatedAt);

            query = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            return await query.ToListAsync();
        }

        public async Task<int> CountByAccountAsync(
            Guid accountId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            TransactionType? type = null)
        {
            var query = _context.Transactions
                .AsNoTracking()
                .Where(t =>
                    t.SourceAccountId == accountId ||
                    t.TargetAccountId == accountId);

            if (startDate.HasValue)
                query = query.Where(t => t.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.CreatedAt <= endDate.Value);

            if (type.HasValue)
                query = query.Where(t => t.Type == type.Value);

            return await query.CountAsync();
        }

        public async Task<List<Transaction>> GetStatementAsync(Guid accountId, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Transactions
                .Where(t => t.SourceAccountId == accountId || t.TargetAccountId == accountId);

            if (startDate.HasValue)
                query = query.Where(t => t.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.CreatedAt <= endDate.Value);

            return await query
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<decimal> GetBalanceBeforeAsync(Guid accountId, DateTime date)
        {
            var credits = await _context.Transactions
                .Where(t => t.TargetAccountId == accountId && t.CreatedAt < date)
                .SumAsync(t => t.Amount);

            var debits = await _context.Transactions
                .Where(t => t.SourceAccountId == accountId && t.CreatedAt < date)
                .SumAsync(t => t.Amount);

            return credits - debits;
        }

        public async Task<List<Transaction>> GetStatementAsync(
            Guid accountId,
            DateTime? startDate,
            DateTime? endDate,
            TransactionType? type,
            int page,
            int pageSize)
        {
            var query = _context.Transactions
                .AsNoTracking()
                .Where(t => t.SourceAccountId == accountId || t.TargetAccountId == accountId);

            if (startDate.HasValue)
                query = query.Where(t => t.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.CreatedAt <= endDate.Value);

            if (type.HasValue)
                query = query.Where(t => t.Type == type.Value);

            return await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountStatementAsync(
            Guid accountId,
            DateTime? startDate,
            DateTime? endDate,
            TransactionType? type)
        {
            var query = _context.Transactions
                .AsNoTracking()
                .Where(t => t.SourceAccountId == accountId || t.TargetAccountId == accountId);

            if (startDate.HasValue)
                query = query.Where(t => t.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.CreatedAt <= endDate.Value);

            if (type.HasValue)
                query = query.Where(t => t.Type == type.Value);

            return await query.CountAsync();
        }
    }
}