namespace SolarTracker.Tests.IntegrationTests.Common;

[CollectionDefinition(Name)]
public sealed class ApiIntegrationCollection : ICollectionFixture<SqliteApiIntegrationTestFixture>
{
    public const string Name = "Api Integration";
}
