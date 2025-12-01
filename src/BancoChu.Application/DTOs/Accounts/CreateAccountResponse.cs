namespace BancoChu.Application.DTOs.Accounts
{
    public class CreateAccountResponse
    {
        public Guid Id { get; set; }
        public string? HolderName { get; set; }
        public string? Document { get; set; }
        public string? AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}