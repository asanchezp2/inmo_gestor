using System;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using RealEstateAPI.Application.DTOs;
using RealEstateAPI.Application.Services;
using RealEstateAPI.Domain.Entities;
using RealEstateAPI.Domain.Enums;
using RealEstateAPI.Domain.Interfaces;
using Xunit;

namespace RealEstateAPI.Tests.Application.Services
{
    public class PropertyServiceTests
    {
        private readonly Mock<IPropertyRepository> _propertyRepoMock = new();
        private readonly Mock<IAdvisorRepository> _advisorRepoMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ILogger<PropertyService>> _loggerMock = new();

        private PropertyService CreateService() =>
            new(_propertyRepoMock.Object, _advisorRepoMock.Object, _mapperMock.Object, _loggerMock.Object);

        [Fact(DisplayName = "PropertyService: CreateAsync debe generar código y retornar DTO")]
        public async Task CreateAsync_ShouldGenerateCodeAndReturnDTO()
        {
            // Arrange: DTO completo con datos válidos
            var dto = new PropertyCreateDTO
            {
                AdvisorId = 1,
                Type = PropertyType.Casa,
                Zone = Zone.Norte,
                Status = PropertyStatus.EnVenta,
                Title = "Casa Moderna",
                Description = "Casa amplia con jardín",
                Price = 250000,
                Area = 120,
                Address = "Av. Principal 123",
                AvailableDate = DateTime.UtcNow.AddDays(1),
                ImageUrls = ["img1.jpg", "img2.jpg"]
            };

            // Entidad simulada
            var property = new Property
            {
                PropertyId = "CASA-NORTE-12345",
                PropertyCode = "CASA-NORTE-12345",
                Title = dto.Title,
                Price = dto.Price,
                Area = dto.Area,
                AdvisorId = dto.AdvisorId
            };

            // DTO esperado
            var responseDto = new PropertyResponseDTO
            {
                PropertyId = property.PropertyId,
                PropertyCode = property.PropertyCode,
                Title = property.Title,
                Price = property.Price,
                Area = property.Area,
                AdvisorId = property.AdvisorId
            };

            // Configuración de mocks
            _advisorRepoMock.Setup(r => r.ExistsAsync(dto.AdvisorId)).ReturnsAsync(true);
            _mapperMock.Setup(m => m.Map<Property>(dto)).Returns(property);
            _propertyRepoMock.Setup(r => r.CreateAsync(It.IsAny<Property>())).ReturnsAsync(property);
            _propertyRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync(property);
            _mapperMock.Setup(m => m.Map<PropertyResponseDTO>(property)).Returns(responseDto);

            var service = CreateService();

            // Act
            var result = await service.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("CASA-NORTE-12345", result.PropertyCode);
            Assert.Equal("Casa Moderna", result.Title);
            Assert.Equal(250000, result.Price);
            Assert.Equal(120, result.Area);
        }

        [Fact(DisplayName = "PropertyService: DeleteAsync debe eliminar propiedad si existe")]
        public async Task DeleteAsync_ShouldDeletePropertyIfExists()
        {
            // Arrange
            _propertyRepoMock.Setup(r => r.ExistsAsync("P1")).ReturnsAsync(true);
            _propertyRepoMock.Setup(r => r.DeleteAsync("P1")).Returns(Task.CompletedTask);

            var service = CreateService();

            // Act
            await service.DeleteAsync("P1");

            // Assert
            _propertyRepoMock.Verify(r => r.DeleteAsync("P1"), Times.Once);
        }
    }
}