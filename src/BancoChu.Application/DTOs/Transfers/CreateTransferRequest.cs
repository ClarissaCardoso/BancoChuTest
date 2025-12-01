namespace BancoChu.Application.DTOs.Transfers
{
    public class CreateTransferRequest
    {
        public Guid SourceAccountId { get; set; }
        public Guid TargetAccountId { get; set; }
        public decimal Amount { get; set; }
    }
}