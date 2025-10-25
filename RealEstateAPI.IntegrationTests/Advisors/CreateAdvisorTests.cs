using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using RealEstateAPI.Application.DTOs;
using Xunit;

namespace RealEstateAPI.IntegrationTests.Advisors
{
    public class CreateAdvisorTests : IntegrationTestBase
    {
        public CreateAdvisorTests(CustomWebApplicationFactory<Program> factory) : base(factory) { }

        [Fact(DisplayName = "POST /api/advisors debe crear un asesor")]
        public async Task Post_ShouldCreateAdvisor()
        {
            // Arrange
            var dto = new AdvisorCreateDTO
            {
                FullName = "Armando Sánchez",
                Email = "armando@example.com",
                PrimaryPhone = "123456789"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/advisors", dto);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var advisor = await response.Content.ReadFromJsonAsync<AdvisorResponseDTO>();
            advisor.Should().NotBeNull();
            advisor!.FullName.Should().Be("Armando Sánchez");
        }
    }
}