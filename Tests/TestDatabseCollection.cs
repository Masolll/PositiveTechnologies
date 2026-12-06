using Xunit;

namespace Tests
{
    [CollectionDefinition("Database collection")]
    public class TestDatabseCollection : ICollectionFixture<TestDatabaseFixture>
    {
    }
}
