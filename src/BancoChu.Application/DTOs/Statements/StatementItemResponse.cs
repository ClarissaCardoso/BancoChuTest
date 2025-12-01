using BancoChu.Domain.Enums;

namespace BancoChu.Application.DTOs.Statements
{
    public class StatementItemResponse
    {
        public Guid TransactionId { get; set; }
        public TransactionType Type { get; set; }
        public TransactionCategory Category { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}