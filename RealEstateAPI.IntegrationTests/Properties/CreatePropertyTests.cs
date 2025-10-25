using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RealEstateAPI.Application.DTOs;
using RealEstateAPI.Domain.Entities;
using RealEstateAPI.Domain.Enums;
using Xunit;

namespace RealEstateAPI.IntegrationTests.Properties
{
    public class CreatePropertyTests : IntegrationTestBase
    {
        public CreatePropertyTests(CustomWebApplicationFactory<Program> factory) : base(factory) { }

        [Fact(DisplayName = "POST /api/properties debe crear una propiedad")]
        public async Task Post_ShouldCreateProperty()
        {
            // ✅ Crear Advisor antes de enviar la solicitud
            await SeedDataAsync(async context =>
            {
                context.Advisors.Add(new Advisor
                {
                    AdvisorId = 1,
                    FullName = "Juan Pérez",
                    Email = "juan@example.com",
                    PrimaryPhone = "123456789",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });
            });

            // Verificar que el Advisor existe
            var advisorExists = await ExecuteDbContextAsync(async context =>
                await context.Advisors.AnyAsync(a => a.AdvisorId == 1));
            advisorExists.Should().BeTrue("El advisor debe existir antes de crear la propiedad");

            // ✅ Crear DTO completo
            var dto = new PropertyCreateDTO
            {
                AdvisorId = 1,
                Type = PropertyType.Casa,
                Zone = Zone.Norte,
                Status = PropertyStatus.EnVenta,
                Title = "Casa Moderna",
                Description = "Casa amplia con jardín y terraza",
                Price = 250000,
                Area = 120,
                Address = "Av. Principal 123",
                Bedrooms = 3,
                Bathrooms = 2,
                ParkingSpots = 1,
                AvailableDate = DateTime.UtcNow.AddDays(1),
                ImageUrls = new List<string> { "img1.jpg", "img2.jpg" }
            };

            // ✅ Act
            var response = await _client.PostAsJsonAsync("/api/properties", dto);

            // ✅ Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created, $"Respuesta: {await response.Content.ReadAsStringAsync()}");

            var property = await response.Content.ReadFromJsonAsync<PropertyResponseDTO>();
            property.Should().NotBeNull();
            property!.Title.Should().Be("Casa Moderna");
            property.PropertyCode.Should().StartWith("CASA-NORTE-");
            property.AdvisorId.Should().Be(1);
        }
    }
}