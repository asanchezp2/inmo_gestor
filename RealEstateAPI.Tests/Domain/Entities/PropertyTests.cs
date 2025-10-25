using System;
using RealEstateAPI.Domain.Entities;
using RealEstateAPI.Domain.Enums;
using Xunit;

namespace RealEstateAPI.Tests.Domain.Entities
{
    public class PropertyTests
    {
        [Fact(DisplayName = "Property: valores por defecto deben inicializarse correctamente")]
        public void Property_DefaultValues_ShouldBeInitializedCorrectly()
        {
            // Arrange
            var property = new Property();

            // Assert
            Assert.Equal(string.Empty, property.PropertyId);
            Assert.Equal(string.Empty, property.PropertyCode);
            Assert.Equal(PropertyType.Terreno, property.Type); // default enum value
            Assert.Equal(PropertyStatus.EnVenta, property.Status); // default enum value
            Assert.Equal(string.Empty, property.Title);
            Assert.Equal(string.Empty, property.Description);
            Assert.Equal(0, property.Price);
            Assert.Equal(0, property.Area);
            Assert.Equal(Zone.Norte, property.Zone); // default enum value
            Assert.Equal(string.Empty, property.Address);
            Assert.Null(property.Bedrooms);
            Assert.Null(property.Bathrooms);
            Assert.Null(property.ParkingSpots);
            Assert.False(property.HasImages);
            Assert.Equal("[]", property.ImageUrls);
            Assert.Equal(DateTime.MinValue, property.AvailableDate);
            Assert.Null(property.ClosedDate);
            Assert.True((DateTime.UtcNow - property.CreatedAt).TotalSeconds < 5);
            Assert.True((DateTime.UtcNow - property.UpdatedAt).TotalSeconds < 5);
            Assert.Equal(0, property.AdvisorId);
            Assert.Null(property.Advisor);
        }

        [Fact(DisplayName = "Property: debe poder vincularse correctamente a un asesor")]
        public void Property_CanBeLinkedToAdvisor()
        {
            // Arrange
            var advisor = new Advisor
            {
                AdvisorId = 1,
                FullName = "Armando Sánchez"
            };

            var property = new Property
            {
                PropertyId = "CASA-NORTE-12345",
                AdvisorId = advisor.AdvisorId,
                Advisor = advisor
            };

            // Assert
            Assert.Equal(1, property.AdvisorId);
            Assert.NotNull(property.Advisor);
            Assert.Equal("Armando Sánchez", property.Advisor.FullName);
        }

        [Fact(DisplayName = "Property: ClosedDate debe ser nulo si el estado es activo")]
        public void Property_ClosedDate_ShouldBeNull_WhenStatusIsActive()
        {
            // Arrange
            var property = new Property
            {
                Status = PropertyStatus.EnVenta
            };

            // Assert
            Assert.Null(property.ClosedDate);
        }
    }
}