using System;
using System.Collections.Generic;
using FluentValidation.TestHelper;
using RealEstateAPI.Application.DTOs;
using RealEstateAPI.Application.Validators;
using RealEstateAPI.Domain.Enums;
using Xunit;

namespace RealEstateAPI.Tests.Application.Validators
{
    public class PropertyValidatorTests
    {
        [Fact(DisplayName = "PropertyCreateValidator: debe validar correctamente un DTO válido")]
        public void PropertyCreateValidator_ShouldValidateValidDTO()
        {
            var dto = new PropertyCreateDTO
            {
                Title = "Casa moderna",
                Description = "Amplia casa con jardín",
                Price = 300000,
                Area = 150,
                Address = "Av. Central 456",
                AvailableDate = DateTime.UtcNow.AddDays(1),
                AdvisorId = 1,
                ImageUrls = new List<string> { "url1", "url2" }
            };

            var validator = new PropertyCreateValidator();
            var result = validator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact(DisplayName = "PropertyCreateValidator: debe fallar si el precio es cero")]
        public void PropertyCreateValidator_ShouldFailIfPriceIsZero()
        {
            var dto = new PropertyCreateDTO { Price = 0, Area = 100, AdvisorId = 1, Title = "Casa", Description = "Desc", Address = "Dir", AvailableDate = DateTime.UtcNow.AddDays(1) };
            var validator = new PropertyCreateValidator();

            var result = validator.TestValidate(dto);
            result.ShouldHaveValidationErrorFor(x => x.Price);
        }

        [Fact(DisplayName = "PropertyUpdateValidator: debe validar correctamente un DTO válido")]
        public void PropertyUpdateValidator_ShouldValidateValidDTO()
        {
            var dto = new PropertyUpdateDTO
            {
                Title = "Casa renovada",
                Description = "Descripción actualizada",
                Price = 280000,
                Area = 140,
                Address = "Calle Nueva 789",
                AvailableDate = DateTime.UtcNow.AddDays(2),
                ImageUrls = new List<string> { "img1", "img2" }
            };

            var validator = new PropertyUpdateValidator();
            var result = validator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact(DisplayName = "PropertyStatusUpdateValidator: debe aceptar valores válidos del enum")]
        public void PropertyStatusUpdateValidator_ShouldAcceptValidEnum()
        {
            var dto = new PropertyStatusUpdateDTO
            {
                Status = PropertyStatus.Vendido
            };

            var validator = new PropertyStatusUpdateValidator();
            var result = validator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}