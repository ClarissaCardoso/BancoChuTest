using BancoChu.Domain.Enums;

namespace BancoChu.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid SourceAccountId { get; private set; }
    public Guid TargetAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; } // Credit / Debit
    public TransactionCategory Category { get; private set; } // Transfer / Manual etc.
    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // === Necessário para o EF Core ===
    private Transaction() { }

    public Transaction(Guid sourceId, Guid targetId, decimal amount, TransactionType type, TransactionCategory category, string description)
    {
        if (amount <= 0)
            throw new Exception("Transaction amount must be greater than zero.");

        SourceAccountId = sourceId;
        TargetAccountId = targetId;
        Amount = amount;
        Type = type;
        Category = category;
        Description = description;
    }
}