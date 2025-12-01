using System.Text.Json.Serialization;

namespace BancoChu.Application.DTOs.Accounts
{
    public class ManualDebitRequest
    {
        [JsonIgnore]
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }
    }
}