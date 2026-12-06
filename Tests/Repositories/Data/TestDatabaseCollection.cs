using Xunit;

namespace Tests.Repositories.Data
{
    [CollectionDefinition("Database collection")]
    public class TestDatabaseCollection : ICollectionFixture<TestDatabaseFixture>
    {
    }
}
