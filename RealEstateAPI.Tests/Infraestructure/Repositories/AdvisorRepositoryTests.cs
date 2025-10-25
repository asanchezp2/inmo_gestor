using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RealEstateAPI.Domain.Entities;
using RealEstateAPI.Infrastructure.Data;
using RealEstateAPI.Infrastructure.Repositories;
using Xunit;

namespace RealEstateAPI.Tests.Infraestructure.Repositories
{
    public class AdvisorRepositoryTests
    {
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "AdvisorRepoTestDB")
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact(DisplayName = "AdvisorRepository: CreateAsync debe agregar un asesor")]
        public async Task CreateAsync_ShouldAddAdvisor()
        {
            // Arrange: usar base de datos única para evitar datos acumulados
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);
            var repo = new AdvisorRepository(context);

            var advisor = new Advisor
            {
                FullName = "Armando Sánchez",
                PrimaryPhone = "123456789"
            };

            // Act
            var result = await repo.CreateAsync(advisor);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Armando Sánchez", result.FullName);
            Assert.Equal(1, await context.Advisors.CountAsync()); // Ahora será 1
        }

        [Fact(DisplayName = "AdvisorRepository: GetByIdAsync debe retornar asesor con propiedades")]
        public async Task GetByIdAsync_ShouldReturnAdvisorWithProperties()
        {
            using var context = CreateContext();
            var advisor = new Advisor { AdvisorId = 1, FullName = "Laura", PrimaryPhone = "555123456" };
            var property = new Property { PropertyId = "P1", Title = "Casa", AdvisorId = 1 };

            context.Advisors.Add(advisor);
            context.Properties.Add(property);
            await context.SaveChangesAsync();

            var repo = new AdvisorRepository(context);
            var result = await repo.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Single(result.Properties);
        }

        [Fact(DisplayName = "AdvisorRepository: ExistsAsync debe retornar true si existe")]
        public async Task ExistsAsync_ShouldReturnTrueIfExists()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Base única
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Advisors.Add(new Advisor { AdvisorId = 1, FullName = "Test Advisor", PrimaryPhone = "123456789" });
            await context.SaveChangesAsync();

            var repo = new AdvisorRepository(context);
            var exists = await repo.ExistsAsync(1);

            Assert.True(exists);
        }
    }
}