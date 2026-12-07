using Xunit;

namespace LogicBuilder.EntityFrameworkCore.SqlServer.Tests
{
    [CollectionDefinition("DatabaseCollection")]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        // This class has no code. It is only used to anchor the shared fixture.
    }
}
