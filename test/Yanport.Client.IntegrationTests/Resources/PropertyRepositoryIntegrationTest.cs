using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Withywoods.Yanport.Client.Repositories;
using Xunit;

namespace Withywoods.Yanport.Client.IntegrationTests.Resources
{
    public class PropertyRepositoryIntegrationTest : RepositoryIntegrationTestBase
    {
        // checks the client registration offline, while the sandbox tests below wait for credentials
        [Fact]
        public void BuildRepository_WithClientRegistered_ReturnsRepository()
        {
            BuildRepository().Should().NotBeNull();
        }

        [Fact(Skip = "needs the Yanport__Sandbox__* variables",
            SkipUnless = nameof(YanportClientConfiguration.IsDefined),
            SkipType = typeof(YanportClientConfiguration))]
        public async Task PropertyRepositorySandboxFindAllAsync_ReturnToken()
        {
            // Arrange
            var repository = BuildRepository();

            // Act
            var output = await repository.FindAllAsync("?from=0&size=5&marketingTypes=SALE&active=true&published=true");

            // Assert
            output.Should().NotBeNullOrEmpty();
        }

        [Fact(Skip = "needs the Yanport__Sandbox__* variables",
            SkipUnless = nameof(YanportClientConfiguration.IsDefined),
            SkipType = typeof(YanportClientConfiguration))]
        public async Task RentalRouenPropertyRepositorySandboxFindAllAsync_ReturnToken()
        {
            // Arrange
            var repository = BuildRepository();

            // Act
            // &roomCounts=2
            var output = await repository.FindAllAsync("?from=0&size=100&marketingTypes=RENT&zipCodes=76000&surfaceMin=50&surfaceMax=90&active=true&published=true&priceMax=700&q=balcon");

            // Assert
            output.Should().NotBeNull();
            output.Should().NotBeEmpty();

            var sb = new StringBuilder();
            sb.AppendLine("ZipCode;ParcelIds;Ads0Url;ConstructionYear;Equipments;HeatingMode;Surface;RoomCount;RelevantPrice;RentalExpensesIncluded");
            output.ForEach(x => sb.AppendLine($"{x.Address.ZipCode};{string.Join(",", x.Address.ParcelIds)};{x.Ads[0].Url};{x.Features.Construction.Year};{x.Features.Descriptive.Equipments.Furniture};"
                + $"{x.Features.Energy.HeatingMode};{x.Features.Geometry.Surface};{x.Features.Geometry.RoomCount};{x.Marketing.RelevantPrice};{x.Marketing.RentalExpensesIncluded}"));
            var csv = sb.ToString();
            csv.Should().NotBeNullOrEmpty();
        }

        [Fact(Skip = "needs the Yanport__Sandbox__* variables",
            SkipUnless = nameof(YanportClientConfiguration.IsDefined),
            SkipType = typeof(YanportClientConfiguration))]
        public async Task RentalAnnecyPropertyRepositorySandboxFindAllAsync_ReturnToken()
        {
            // Arrange
            var repository = BuildRepository();

            // Act
            var zipCodes = string.Join("&zipCodes=", "74000,74370,74600,74940,74960".Split(','));
            var output = await repository.FindAllAsync($"?from=0&size=5&marketingTypes=RENT&zipCodes={zipCodes}&surfaceMin=80&surfaceMax=180&active=true&published=true&priceMax=3000");

            // Assert
            output.Should().NotBeNull();
            output.Should().NotBeEmpty();

            var sb = new StringBuilder();
            sb.AppendLine("ZipCode;ParcelIds;Ads0Url;ConstructionYear;Equipments;HeatingMode;Surface;RoomCount;RelevantPrice;RentalExpensesIncluded");
            output.ForEach(x => sb.AppendLine($"{x.Address.ZipCode};{string.Join(",", x.Address.ParcelIds)};{x.Ads[0].Url};{x.Features.Construction.Year};{x.Features.Descriptive.Equipments.Furniture};"
                + $"{x.Features.Energy.HeatingMode};{x.Features.Geometry.Surface};{x.Features.Geometry.RoomCount};{x.Marketing.RelevantPrice};{x.Marketing.RentalExpensesIncluded}"));
            var csv = sb.ToString();
            csv.Should().NotBeNullOrEmpty();
        }

        private PropertyRepository BuildRepository()
        {
            var logger = ServiceProvider.GetService<ILogger<PropertyRepository>>() ?? throw new NullReferenceException();
            var httpClientFactory = ServiceProvider.GetService<IHttpClientFactory>() ?? throw new NullReferenceException();

            return new PropertyRepository(Configuration, logger, httpClientFactory);
        }
    }
}
