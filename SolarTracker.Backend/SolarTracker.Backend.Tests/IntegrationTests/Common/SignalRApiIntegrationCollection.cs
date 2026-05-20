namespace SolarTracker.Tests.IntegrationTests.Common;

[CollectionDefinition(Name)]
public sealed class SignalRApiIntegrationCollection : ICollectionFixture<SignalRSqliteApiIntegrationTestFixture>
{
    public const string Name = "SignalR Api Integration";
}
