using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using RealEstateAPI.Application.DTOs;
using RealEstateAPI.Application.Services;
using RealEstateAPI.Domain.Entities;
using RealEstateAPI.Domain.Interfaces;
using Xunit;

namespace RealEstateAPI.Tests.Application.Services
{
    public class AdvisorServiceTests
    {
        private readonly Mock<IAdvisorRepository> _repoMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ILogger<AdvisorService>> _loggerMock = new();

        private AdvisorService CreateService() =>
            new AdvisorService(_repoMock.Object, _mapperMock.Object, _loggerMock.Object);

        [Fact(DisplayName = "AdvisorService: GetByIdAsync debe retornar DTO si existe")]
        public async Task GetByIdAsync_ShouldReturnDTO_WhenAdvisorExists()
        {
            var advisor = new Advisor { AdvisorId = 1, FullName = "Armando" };
            var dto = new AdvisorResponseDTO { AdvisorId = 1, FullName = "Armando" };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(advisor);
            _mapperMock.Setup(m => m.Map<AdvisorResponseDTO>(advisor)).Returns(dto);

            var service = CreateService();
            var result = await service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Armando", result.FullName);
        }

        [Fact(DisplayName = "AdvisorService: CreateAsync debe crear y retornar DTO")]
        public async Task CreateAsync_ShouldCreateAdvisorAndReturnDTO()
        {
            var createDto = new AdvisorCreateDTO { FullName = "Nuevo Asesor", PrimaryPhone = "123" };
            var advisor = new Advisor { AdvisorId = 1, FullName = "Nuevo Asesor" };
            var responseDto = new AdvisorResponseDTO { AdvisorId = 1, FullName = "Nuevo Asesor" };

            _mapperMock.Setup(m => m.Map<Advisor>(createDto)).Returns(advisor);
            _repoMock.Setup(r => r.CreateAsync(advisor)).ReturnsAsync(advisor);
            _mapperMock.Setup(m => m.Map<AdvisorResponseDTO>(advisor)).Returns(responseDto);

            var service = CreateService();
            var result = await service.CreateAsync(createDto);

            Assert.Equal(1, result.AdvisorId);
            Assert.Equal("Nuevo Asesor", result.FullName);
        }

        [Fact(DisplayName = "AdvisorService: UpdateAsync debe lanzar excepción si no existe")]
        public async Task UpdateAsync_ShouldThrowIfAdvisorNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Advisor?)null);

            var service = CreateService();

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                service.UpdateAsync(99, new AdvisorUpdateDTO()));
        }

        [Fact(DisplayName = "AdvisorService: GetAllAsync debe retornar lista de DTOs")]
        public async Task GetAllAsync_ShouldReturnListOfDTOs()
        {
            var advisors = new List<Advisor>
            {
                new Advisor { AdvisorId = 1, FullName = "A1" },
                new Advisor { AdvisorId = 2, FullName = "A2" }
            };

            var dtos = new List<AdvisorResponseDTO>
            {
                new AdvisorResponseDTO { AdvisorId = 1, FullName = "A1" },
                new AdvisorResponseDTO { AdvisorId = 2, FullName = "A2" }
            };

            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(advisors);
            _mapperMock.Setup(m => m.Map<IEnumerable<AdvisorResponseDTO>>(advisors)).Returns(dtos);

            var service = CreateService();
            var result = await service.GetAllAsync();

            Assert.Equal(2, result.Count());
        }
    }
}