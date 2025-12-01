using BancoChu.Domain.Enums;

namespace BancoChu.Application.DTOs.Statements
{
    public class GetStatementRequest
    {
        public Guid AccountId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public TransactionType? Type { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}