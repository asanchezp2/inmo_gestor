using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RealEstateAPI.Domain.Entities;
using RealEstateAPI.Domain.Enums;
using RealEstateAPI.Infrastructure.Data;
using RealEstateAPI.Infrastructure.Repositories;
using Xunit;

namespace RealEstateAPI.Tests.Infrastructure.Repositories
{
    public class PropertyRepositoryTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Base única por test
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact(DisplayName = "PropertyRepository: GetAllAsync debe aplicar filtros y paginación")]
        public async Task GetAllAsync_ShouldApplyFiltersAndPagination()
        {
            using var context = CreateContext();

            // ? Crear Advisor antes de insertar propiedades
            var advisor = new Advisor
            {
                AdvisorId = 1,
                FullName = "Juan Pérez",
                Email = "juan@example.com",
                PrimaryPhone = "123456789",
                CreatedAt = DateTime.UtcNow
            };
            context.Advisors.Add(advisor);
            await context.SaveChangesAsync();

            // ? Insertar propiedades completas que cumplan con los filtros
            var propertiesToAdd = new List<Property>
            {
                new Property
                {
                    PropertyId = "P1",
                    PropertyCode = "CASA-NORTE-11111",
                    Title = "Casa 1",
                    Description = "Casa amplia con jardín",
                    Price = 100000,
                    Area = 100,
                    Address = "Av. Norte 123",
                    Type = PropertyType.Casa,
                    Zone = Zone.Norte,
                    Status = PropertyStatus.EnVenta,
                    AdvisorId = advisor.AdvisorId,
                    CreatedAt = DateTime.UtcNow
                },
                new Property
                {
                    PropertyId = "P2",
                    PropertyCode = "CASA-NORTE-22222",
                    Title = "Casa 2",
                    Description = "Casa moderna con terraza",
                    Price = 200000,
                    Area = 150,
                    Address = "Av. Norte 456",
                    Type = PropertyType.Casa,
                    Zone = Zone.Norte,
                    Status = PropertyStatus.EnVenta,
                    AdvisorId = advisor.AdvisorId,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Properties.AddRange(propertiesToAdd);
            await context.SaveChangesAsync();

            // ? Validar que los datos se guardaron
            Assert.Equal(2, await context.Properties.CountAsync());

            var repo = new PropertyRepository(context);

            // Act: aplicar filtros y paginación
            var (properties, totalCount) = await repo.GetAllAsync(
                PropertyType.Casa, null, null, null, Zone.Norte, null, null, null, 1, 10);

            // Assert
            Assert.Equal(2, totalCount);
            Assert.Equal(2, properties.Count());
        }
    }
}