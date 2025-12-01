using BancoChu.Domain.Entities;
using BancoChu.Domain.Repositories;
using BancoChu.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BancoChu.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _context;

    public AccountRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Account account)
    {
        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Account account)
    {
        _context.Accounts.Update(account);
        await _context.SaveChangesAsync();
    }

    public Task<Account?> GetByIdAsync(Guid id)
    {
        return _context.Accounts.FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<Account?> GetByDocumentAsync(string document)
    {
        return _context.Accounts.FirstOrDefaultAsync(x => x.Document == document);
    }

    public Task<Account?> GetByAccountNumberAsync(string accountNumber)
    {
        return _context.Accounts.FirstOrDefaultAsync(x => x.AccountNumber == accountNumber);
    }

    public async Task<IEnumerable<Account>> GetAllAsync()
    {
        return await _context.Accounts.ToListAsync();
    }

    public async Task DeleteAsync(Account account)
    {
        _context.Accounts.Remove(account);
        await _context.SaveChangesAsync();
    }
}