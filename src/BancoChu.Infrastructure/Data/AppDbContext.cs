using BancoChu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BancoChu.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    //public DbSet<Account> Accounts => Set<Account>();
    //public DbSet<Transaction> Transactions => Set<Transaction>();

    public DbSet<Account> Accounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.HolderName).HasMaxLength(200).IsRequired();
            b.Property(x => x.Balance).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Transaction>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Type).HasMaxLength(20);
            b.Property(x => x.Amount).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Transaction>().ToTable("Transactions");
    }
}
