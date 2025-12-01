namespace BancoChu.Application.DTOs.Transfers
{
    public class CreateTransferResponse
    {
        public Guid OutgoingTransactionId { get; set; }
        public Guid IncomingTransactionId { get; set; }
        public Guid SourceAccountId { get; set; }
        public Guid TargetAccountId { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}