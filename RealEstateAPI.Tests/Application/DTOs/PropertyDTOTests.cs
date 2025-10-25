using System;
using System.Collections.Generic;
using RealEstateAPI.Application.DTOs;
using RealEstateAPI.Domain.Enums;
using Xunit;

namespace RealEstateAPI.Tests.Application.DTOs
{
    public class PropertyDTOTests
    {
        [Fact(DisplayName = "PropertyCreateDTO: valores por defecto deben inicializarse correctamente")]
        public void PropertyCreateDTO_DefaultValues_ShouldBeInitializedCorrectly()
        {
            var dto = new PropertyCreateDTO();

            Assert.Equal(PropertyType.Terreno, dto.Type);
            Assert.Equal(PropertyStatus.EnVenta, dto.Status);
            Assert.Equal(string.Empty, dto.Title);
            Assert.Equal(string.Empty, dto.Description);
            Assert.Equal(0, dto.Price);
            Assert.Equal(0, dto.Area);
            Assert.Equal(Zone.Norte, dto.Zone);
            Assert.Equal(string.Empty, dto.Address);
            Assert.Null(dto.Bedrooms);
            Assert.Null(dto.Bathrooms);
            Assert.Null(dto.ParkingSpots);
            Assert.Empty(dto.ImageUrls);
            Assert.Equal(DateTime.MinValue, dto.AvailableDate);
            Assert.Equal(0, dto.AdvisorId);
        }

        [Fact(DisplayName = "PropertyUpdateDTO: valores por defecto deben inicializarse correctamente")]
        public void PropertyUpdateDTO_DefaultValues_ShouldBeInitializedCorrectly()
        {
            var dto = new PropertyUpdateDTO();

            Assert.Equal(string.Empty, dto.Title);
            Assert.Equal(string.Empty, dto.Description);
            Assert.Equal(0, dto.Price);
            Assert.Equal(0, dto.Area);
            Assert.Equal(string.Empty, dto.Address);
            Assert.Null(dto.Bedrooms);
            Assert.Null(dto.Bathrooms);
            Assert.Null(dto.ParkingSpots);
            Assert.Empty(dto.ImageUrls);
            Assert.Equal(DateTime.MinValue, dto.AvailableDate);
        }

        [Fact(DisplayName = "PropertyStatusUpdateDTO: debe aceptar estado de propiedad")]
        public void PropertyStatusUpdateDTO_ShouldAcceptStatus()
        {
            var dto = new PropertyStatusUpdateDTO
            {
                Status = PropertyStatus.Vendido
            };

            Assert.Equal(PropertyStatus.Vendido, dto.Status);
        }

        [Fact(DisplayName = "PropertyResponseDTO: debe contener datos completos de propiedad")]
        public void PropertyResponseDTO_ShouldContainPropertyData()
        {
            var now = DateTime.UtcNow;
            var dto = new PropertyResponseDTO
            {
                PropertyId = "CASA-NORTE-12345",
                PropertyCode = "CASA-NORTE-12345",
                Type = "Casa",
                Status = "EnVenta",
                Title = "Casa amplia",
                Description = "Casa con jardín",
                Price = 250000,
                Area = 120,
                Zone = "Norte",
                Address = "Av. Principal 123",
                Bedrooms = 3,
                Bathrooms = 2,
                ParkingSpots = 1,
                HasImages = true,
                ImageUrls = new List<string> { "url1", "url2" },
                AvailableDate = now,
                ClosedDate = null,
                CreatedAt = now,
                UpdatedAt = now,
                AdvisorId = 1,
                Advisor = new AdvisorSummaryDTO
                {
                    AdvisorId = 1,
                    FullName = "Armando Sánchez",
                    PrimaryPhone = "123456789"
                }
            };

            Assert.Equal("CASA-NORTE-12345", dto.PropertyId);
            Assert.Equal("Casa", dto.Type);
            Assert.Equal("EnVenta", dto.Status);
            Assert.Equal(250000, dto.Price);
            Assert.Equal(120, dto.Area);
            Assert.Equal("Norte", dto.Zone);
            Assert.Equal("Av. Principal 123", dto.Address);
            Assert.Equal(3, dto.Bedrooms);
            Assert.Equal(2, dto.Bathrooms);
            Assert.Equal(1, dto.ParkingSpots);
            Assert.True(dto.HasImages);
            Assert.Equal(2, dto.ImageUrls.Count);
            Assert.Equal(now, dto.AvailableDate);
            Assert.Equal(now, dto.CreatedAt);
            Assert.Equal(now, dto.UpdatedAt);
            Assert.NotNull(dto.Advisor);
            Assert.Equal("Armando Sánchez", dto.Advisor.FullName);
        }

        [Fact(DisplayName = "PropertyListResponseDTO: debe contener propiedades y metadatos de paginación")]
        public void PropertyListResponseDTO_ShouldContainPropertiesAndPagination()
        {
            var dto = new PropertyListResponseDTO
            {
                Properties = new List<PropertyResponseDTO>
                {
                    new PropertyResponseDTO { PropertyId = "CASA-001", Title = "Casa 1" },
                    new PropertyResponseDTO { PropertyId = "CASA-002", Title = "Casa 2" }
                },
                TotalCount = 2,
                Page = 1,
                PageSize = 10,
                TotalPages = 1
            };

            Assert.Equal(2, dto.TotalCount);
            Assert.Equal(1, dto.Page);
            Assert.Equal(10, dto.PageSize);
            Assert.Equal(1, dto.TotalPages);
            Assert.Equal(2, dto.Properties.Count());
        }
    }
}