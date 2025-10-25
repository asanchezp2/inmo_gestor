using System;
using FluentValidation.TestHelper;
using RealEstateAPI.Application.DTOs;
using RealEstateAPI.Application.Validators;
using Xunit;

namespace RealEstateAPI.Tests.Application.Validators
{
    public class AdvisorValidatorTests
    {
        [Fact(DisplayName = "AdvisorCreateValidator: debe validar correctamente un DTO válido")]
        public void AdvisorCreateValidator_ShouldValidateValidDTO()
        {
            var dto = new AdvisorCreateDTO
            {
                FullName = "Armando Sánchez",
                Email = "armando@example.com",
                PrimaryPhone = "123456789"
            };

            var validator = new AdvisorCreateValidator();
            var result = validator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact(DisplayName = "AdvisorCreateValidator: debe fallar si falta el nombre completo")]
        public void AdvisorCreateValidator_ShouldFailIfFullNameMissing()
        {
            var dto = new AdvisorCreateDTO { PrimaryPhone = "123456789" };
            var validator = new AdvisorCreateValidator();

            var result = validator.TestValidate(dto);
            result.ShouldHaveValidationErrorFor(x => x.FullName);
        }

        [Fact(DisplayName = "AdvisorCreateValidator: debe fallar si el email es inválido")]
        public void AdvisorCreateValidator_ShouldFailIfEmailInvalid()
        {
            var dto = new AdvisorCreateDTO
            {
                FullName = "Armando",
                Email = "invalid-email",
                PrimaryPhone = "123456789"
            };

            var validator = new AdvisorCreateValidator();
            var result = validator.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Fact(DisplayName = "AdvisorUpdateValidator: debe validar correctamente un DTO válido")]
        public void AdvisorUpdateValidator_ShouldValidateValidDTO()
        {
            var dto = new AdvisorUpdateDTO
            {
                FullName = "Laura Gómez",
                Email = "laura@example.com",
                PrimaryPhone = "555123456",
                IsActive = true
            };

            var validator = new AdvisorUpdateValidator();
            var result = validator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}