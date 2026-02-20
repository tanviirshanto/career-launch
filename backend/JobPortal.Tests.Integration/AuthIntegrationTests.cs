using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using JobPortal.Application.DTOs.Auth;
using Xunit;

namespace JobPortal.Tests.Integration
{
    public class AuthIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly CustomWebApplicationFactory<Program> _factory;

        public AuthIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Register_ShouldWorkEndToEnd()
        {
            // Arrange
            var client = _factory.CreateClient();
            var dto = new RegisterDto
            {
                Name = "Integration User",
                Email = $"int_{System.Guid.NewGuid()}@test.com",
                Password = "password123",
                Role = "USER"
            };

            // Act
            var response = await client.PostAsJsonAsync("/api/auth/register/user", dto);

            // Assert
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<AuthTestResponse>();
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Data.Email.Should().Be(dto.Email);
            result.Token.Should().NotBeNullOrEmpty();
        }

        private class AuthTestResponse
        {
            public bool Success { get; set; }
            public AuthResponseDto Data { get; set; }
            public string Token { get; set; }
        }
    }
}
