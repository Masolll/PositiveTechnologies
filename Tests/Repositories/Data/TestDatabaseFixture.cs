using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TestTask.Data;

namespace Tests.Repositories.Data
{
    public class TestDatabaseFixture
    {
        private readonly DbContextOptions<ApplicationContext> _options;

        public TestDatabaseFixture()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .AddJsonFile($"appsettings.Development.json", optional: true, reloadOnChange: true)
                .Build();

            var connectionString = configuration
                .GetConnectionString("TestConnection");

            _options = new DbContextOptionsBuilder<ApplicationContext>()
                .UseNpgsql(connectionString)
                .Options;
        }

        public ApplicationContext CreateContext()
        {
            return new ApplicationContext(_options);
        }

        public void InitializeDatabase()
        {
            using var context = CreateContext();

            context.Database.Migrate();
        }
    }
}
