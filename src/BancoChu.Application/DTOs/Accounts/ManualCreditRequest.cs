using System.Text.Json.Serialization;

namespace BancoChu.Application.DTOs.Accounts
{
    public class ManualCreditRequest
    {
        [JsonIgnore]
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }
    }
}