using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RealEstateAPI.Domain.Entities;
using RealEstateAPI.Infrastructure.Data;
using Xunit;

namespace RealEstateAPI.Tests.Infrastructure.Data
{
    public class ApplicationDbContextTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("DbContextTestDB")
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact(DisplayName = "ApplicationDbContext: debe crear DbSets correctamente")]
        public void DbSets_ShouldBeCreated()
        {
            using var context = CreateContext();

            Assert.NotNull(context.Advisors);
            Assert.NotNull(context.Properties);
        }

        [Fact(DisplayName = "ApplicationDbContext: debe permitir agregar y recuperar datos")]
        public async Task ShouldAddAndRetrieveData()
        {
            using var context = CreateContext();

            var advisor = new Advisor { AdvisorId = 1, FullName = "Armando", PrimaryPhone = "123456789" };
            var property = new Property { PropertyId = "P1", Title = "Casa", AdvisorId = 1 };

            context.Advisors.Add(advisor);
            context.Properties.Add(property);
            await context.SaveChangesAsync();

            var retrievedAdvisor = await context.Advisors.Include(a => a.Properties).FirstOrDefaultAsync(a => a.AdvisorId == 1);
            var retrievedProperty = await context.Properties.FirstOrDefaultAsync(p => p.PropertyId == "P1");

            Assert.NotNull(retrievedAdvisor);
            Assert.Equal("Armando", retrievedAdvisor.FullName);
            Assert.NotNull(retrievedProperty);
            Assert.Equal("Casa", retrievedProperty.Title);
        }

        [Fact(DisplayName = "ApplicationDbContext: debe aplicar configuraciones sin errores")]
        public void OnModelCreating_ShouldApplyConfigurations()
        {
            using var context = CreateContext();

            var model = context.Model;
            Assert.NotNull(model.FindEntityType(typeof(Advisor)));
            Assert.NotNull(model.FindEntityType(typeof(Property)));
        }
    }
}