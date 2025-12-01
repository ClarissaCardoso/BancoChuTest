using BancoChu.Application.DTOs.Accounts;
using System;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using BancoChu.Application.DTOs.Statements;

namespace BancoChu.Tests.Api
{
    public class AccountControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "/api/v1/accounts";

        public AccountControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        private async Task<CreateAccountResponse> CreateAccountAsync(CreateAccountRequest request)
        {
            var response = await _client.PostAsJsonAsync(BaseUrl, request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<CreateAccountResponse>();
        }

        private CreateAccountRequest CreateValidAccountRequestAsync()
        {
            return new CreateAccountRequest
            {
                HolderName = "Clarissa Abreu",
                Document = "111.444.777-35",
                AccountNumber = "25200-001"
            };
        }

        [Fact]
        public async Task Create_ShouldReturn201_WhenValid()
        {
            var request = CreateValidAccountRequestAsync();

            var response = await _client.PostAsJsonAsync(BaseUrl, request);

            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var created = await response.Content.ReadFromJsonAsync<CreateAccountResponse>();
            created.Should().NotBeNull();
            created.Id.Should().NotBe(Guid.Empty);
            created.HolderName.Should().Be("Clarissa Abreu");
            created.AccountNumber.Should().Be("25200-001");
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenInvalid()
        {
            var request = new CreateAccountRequest
            {
                HolderName = "",
                Document = "111",
                AccountNumber = ""
            };

            var response = await _client.PostAsJsonAsync(BaseUrl, request);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var errors = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            errors.Should().NotBeNull();
            errors.Errors.Should().ContainKey("HolderName");
            errors.Errors.Should().ContainKey("Document");
            errors.Errors.Should().ContainKey("AccountNumber");
        }

        [Fact]
        public async Task GetById_ShouldReturn404_WhenNotFound()
        {
            var response = await _client.GetAsync($"{BaseUrl}/{Guid.NewGuid()}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Delete_ShouldReturn404_WhenNotFound()
        {
            var response = await _client.DeleteAsync($"{BaseUrl}/{Guid.NewGuid()}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetById_ShouldReturn200_WhenFound()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var response = await _client.GetAsync($"{BaseUrl}/{validAccountCreated.Id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetByDocument_ShouldReturn200_WhenFound()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var response = await _client.GetAsync($"{BaseUrl}/document/{validAccountCreated.Document}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetByDocument_ShouldReturn404_WhenNotFound()
        {
            var response = await _client.GetAsync($"{BaseUrl}/document/INVALID");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetByAccountNumber_ShouldReturn200_WhenFound()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var response = await _client.GetAsync($"{BaseUrl}/number/{validAccountCreated.AccountNumber}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetByAccountNumber_ShouldReturn404_WhenNotFound()
        {
            var response = await _client.GetAsync($"{BaseUrl}/number/NON_EXISTENT");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetAll_ShouldReturn200()
        {
            var response = await _client.GetAsync(BaseUrl);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Update_ShouldReturn204_WhenValid()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var request = new UpdateAccountRequest
            {
                HolderName = "New Name"
            };

            var response = await _client.PutAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}", request);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Delete_ShouldReturn204_WhenDeleted()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var response = await _client.DeleteAsync($"{BaseUrl}/{validAccountCreated.Id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task GetBalance_ShouldReturn404_WhenNotFound()
        {
            var balanceResponse = await _client.GetAsync($"{BaseUrl}/{Guid.NewGuid()}/balance");

            balanceResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Credit_ShouldReturn201_WhenValid()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var creditRequest = new ManualCreditRequest { Amount = 30 };
            var creditResponse = await _client.PostAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}/credit", creditRequest);

            creditResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public async Task Credit_ShouldReturn400_WhenInvalid(int amount)
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var creditRequest = new ManualCreditRequest { Amount = amount };
            var creditResponse = await _client.PostAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}/credit", creditRequest);

            creditResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Debit_ShouldReturn400_WhenInvalid2()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var debitRequest = new ManualDebitRequest { Amount = 0 };
            var debitResponse = await _client.PostAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}/debit", debitRequest);

            debitResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public async Task Debit_ShouldReturn400_WhenInvalid(int amount)
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var debitRequest = new ManualDebitRequest { Amount = amount };
            var debitResponse = await _client.PostAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}/debit", debitRequest);

            debitResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Debit_ShouldReturn201_WhenValid()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var creditRequest = new ManualCreditRequest { Amount = 30 };
            await _client.PostAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}/credit", creditRequest);

            var debitRequest = new ManualDebitRequest { Amount = 20 };
            var debitResponse = await _client.PostAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}/debit", debitRequest);

            debitResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        [Fact]
        public async Task Debit_ShouldReturn409_WhenNoFunds1()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var debitRequest = new ManualDebitRequest { Amount = 20 };
            var debitResponse = await _client.PostAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}/debit", debitRequest);

            debitResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task Debit_ShouldReturn409_WhenNoSufficientFunds()
        {
            var validAccountCreated = await CreateAccountAsync(CreateValidAccountRequestAsync());

            var creditRequest = new ManualCreditRequest { Amount = 20 };
            await _client.PostAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}/credit", creditRequest);

            var debitRequest = new ManualDebitRequest { Amount = 30 };
            var debitResponse = await _client.PostAsJsonAsync($"{BaseUrl}/{validAccountCreated.Id}/debit", debitRequest);

            debitResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }
    }
}
