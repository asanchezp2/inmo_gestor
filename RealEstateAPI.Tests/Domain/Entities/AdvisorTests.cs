using System;
using System.Collections.Generic;
using System.Linq;
using RealEstateAPI.Domain.Entities;
using Xunit;
using Xunit.Abstractions;

namespace RealEstateAPI.Tests.Domain.Entities
{
    public class AdvisorTests
    {
        [Fact(DisplayName = "Advisor: valores por defecto deben inicializarse correctamente")]
        public void Advisor_DefaultValues_ShouldBeInitializedCorrectly()
        {
            // Arrange
            var advisor = new Advisor();

            // Assert
            Assert.Equal(0, advisor.AdvisorId);
            Assert.Equal(string.Empty, advisor.FullName);
            Assert.Null(advisor.Email);
            Assert.Equal(string.Empty, advisor.PrimaryPhone);
            Assert.Null(advisor.SecondaryPhone);
            Assert.True(advisor.IsActive);
            Assert.True((DateTime.UtcNow - advisor.CreatedAt).TotalSeconds < 5);
            Assert.NotNull(advisor.Properties);
            Assert.Empty(advisor.Properties);
        }

        [Fact(DisplayName = "Advisor: debe poder asignar propiedades correctamente")]
        public void Advisor_CanAssignProperties()
        {
            // Arrange
            var advisor = new Advisor
            {
                AdvisorId = 1,
                FullName = "Armando Sánchez",
                PrimaryPhone = "123456789"
            };

            var property = new Property
            {
                PropertyId = "CASA-NORTE-12345",
                Title = "Casa en el norte",
                AdvisorId = advisor.AdvisorId
            };

            // Act
            advisor.Properties.Add(property);

            // Assert
            Assert.Single(advisor.Properties);
            Assert.Equal("CASA-NORTE-12345", advisor.Properties.First().PropertyId);
        }
    }
}
