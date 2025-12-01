namespace BancoChu.Application.DTOs.Statements
{
    public class StatementResponse
    {
        public Guid AccountId { get; set; }
        public string HolderName { get; set; } = string.Empty;
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal TotalDebits { get; set; }
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public List<StatementItemResponse> Transactions { get; set; } = new();
    }
}