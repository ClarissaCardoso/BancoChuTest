using BancoChu.Application.DTOs.Transfers;
using System;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using System.Net.Http.Json;
using FluentAssertions;

namespace BancoChu.Tests.Api
{
    public class TransferControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "/api/v1/transfers";

        public TransferControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenSameAccount()
        {
            var id = Guid.NewGuid();

            var request = new CreateTransferRequest
            {
                SourceAccountId = id,
                TargetAccountId = id,
                Amount = 0
            };

            var response = await _client.PostAsJsonAsync(BaseUrl, request);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Create_ShouldReturn400_WhenInvalid()
        {
            var request = new CreateTransferRequest
            {
                SourceAccountId = Guid.Empty,
                TargetAccountId = Guid.Empty,
                Amount = 0
            };

            var response = await _client.PostAsJsonAsync(BaseUrl, request);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetTransferSummary_ShouldReturn200()
        {
            var fakeId = Guid.NewGuid();

            var response = await _client.GetAsync($"{BaseUrl}/{fakeId}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task CreateTransfer_ShouldReturn400_WhenInvalid()
        {
            var request = new CreateTransferRequest
            {
                SourceAccountId = Guid.Empty,
                TargetAccountId = Guid.Empty,
                Amount = 0
            };

            var response = await _client.PostAsJsonAsync(BaseUrl, request);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}