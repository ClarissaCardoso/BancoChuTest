namespace BancoChu.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string HolderName { get; private set; }
    public string Document { get; private set; }
    public string AccountNumber { get; private set; }
    public decimal Balance { get; private set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    public Account(string holderName, string document, string accountNumber, decimal balance)
    {
        HolderName = holderName;
        Document = document;
        AccountNumber = accountNumber;
        Balance = balance;
    }

    public void Credit(decimal amount) => Balance += amount;

    public void Debit(decimal amount)
    {
        if (Balance - amount < 0)
            throw new Exception("Insufficient funds.");

        Balance -= amount;
    }

    public void UpdateHolderName(string name)
    {
        HolderName = name;
    }
}