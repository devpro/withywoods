using System;
using System.Threading.Tasks;
using AwesomeAssertions;
using Withywoods.Hubspot.Client.Repositories;
using Xunit;

namespace Withywoods.Hubspot.Client.IntegrationTests.Resources;

public class ContactRepositoryIntegrationTest()
    : RepositoryIntegrationTestBase<HubspotClientConfiguration, ContactRepository>(
        new HubspotClientConfiguration(Environment.GetEnvironmentVariable("Environment") ?? "Sandbox") { UseOAuth = false },
        (config, logger, httpClientFactory, tokenProvider) => new ContactRepository(config, logger, httpClientFactory, tokenProvider))
{
    // checks the client registration offline, while the sandbox test below waits for credentials
    [Fact]
    public void BuildRepository_WithClientRegistered_ReturnsRepository()
    {
        BuildRepository().Should().NotBeNull();
    }

    [Fact(Skip = "needs the Hubspot__Sandbox__* variables",
        SkipUnless = nameof(HubspotClientConfiguration.IsDefined),
        SkipType = typeof(HubspotClientConfiguration))]
    public async Task ContactRepositorySandboxFindAllAsync_ReturnToken()
    {
        // Arrange
        var repository = BuildRepository();

        // Act
        var output = await repository.FindAllAsync();

        // Assert
        output.Should().NotBeNull();
    }
}
