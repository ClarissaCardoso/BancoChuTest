namespace BancoChu.Application.DTOs.Accounts
{
    public class CreateAccountRequest
    {
        public string HolderName { get; set; } = string.Empty;
        public string Document { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
    }
}