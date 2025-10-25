using System;
using RealEstateAPI.Application.DTOs;
using Xunit;

namespace RealEstateAPI.Tests.Application.DTOs
{
    public class AdvisorDTOTests
    {
        [Fact(DisplayName = "AdvisorCreateDTO: valores por defecto deben inicializarse correctamente")]
        public void AdvisorCreateDTO_DefaultValues_ShouldBeInitializedCorrectly()
        {
            var dto = new AdvisorCreateDTO();

            Assert.Equal(string.Empty, dto.FullName);
            Assert.Null(dto.Email);
            Assert.Equal(string.Empty, dto.PrimaryPhone);
            Assert.Null(dto.SecondaryPhone);
        }

        [Fact(DisplayName = "AdvisorUpdateDTO: valores por defecto deben inicializarse correctamente")]
        public void AdvisorUpdateDTO_DefaultValues_ShouldBeInitializedCorrectly()
        {
            var dto = new AdvisorUpdateDTO();

            Assert.Equal(string.Empty, dto.FullName);
            Assert.Null(dto.Email);
            Assert.Equal(string.Empty, dto.PrimaryPhone);
            Assert.Null(dto.SecondaryPhone);
            Assert.False(dto.IsActive); // Corregido: por defecto es false
        }

        [Fact(DisplayName = "AdvisorResponseDTO: debe contener datos completos del asesor")]
        public void AdvisorResponseDTO_ShouldContainAdvisorData()
        {
            var now = DateTime.UtcNow;
            var dto = new AdvisorResponseDTO
            {
                AdvisorId = 1,
                FullName = "Armando Sánchez",
                Email = "armando@example.com",
                PrimaryPhone = "123456789",
                SecondaryPhone = "987654321",
                IsActive = true,
                CreatedAt = now
            };

            Assert.Equal(1, dto.AdvisorId);
            Assert.Equal("Armando Sánchez", dto.FullName);
            Assert.Equal("armando@example.com", dto.Email);
            Assert.Equal("123456789", dto.PrimaryPhone);
            Assert.Equal("987654321", dto.SecondaryPhone);
            Assert.True(dto.IsActive);
            Assert.Equal(now, dto.CreatedAt);
        }

        [Fact(DisplayName = "AdvisorSummaryDTO: debe contener datos mínimos del asesor")]
        public void AdvisorSummaryDTO_ShouldContainMinimalAdvisorData()
        {
            var dto = new AdvisorSummaryDTO
            {
                AdvisorId = 2,
                FullName = "Laura Gómez",
                PrimaryPhone = "555123456"
            };

            Assert.Equal(2, dto.AdvisorId);
            Assert.Equal("Laura Gómez", dto.FullName);
            Assert.Equal("555123456", dto.PrimaryPhone);
        }
    }
}