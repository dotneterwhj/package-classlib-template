using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyClassLibrary.IntegrationTests.Infrastructure;

namespace MyClassLibrary.IntegrationTests;

public class MyServiceIntegrationTests : IClassFixture<TestContainerFixture>
{
    private readonly TestContainerFixture _fixture;
    private readonly IMyService _service;
    private readonly ILogger<MyServiceIntegrationTests> _logger;

    public MyServiceIntegrationTests(TestContainerFixture fixture)
    {
        _fixture = fixture;
        _service = _fixture.ServiceProvider.GetRequiredService<IMyService>();
        _logger = _fixture.ServiceProvider.GetRequiredService<ILogger<MyServiceIntegrationTests>>();
    }

    [Fact]
    public async Task ProcessDataAsync_WithExternalDependencies_WorksCorrectly()
    {
        // Arrange
        var input = "integration test data";
        _logger.LogInformation("Starting integration test with PostgreSQL: {ConnectionString}", 
            _fixture.PostgreSqlConnectionString[..50] + "...");

        // Act
        var result = await _service.ProcessDataAsync(input);

        // Assert
        result.Should().Be("Processed: INTEGRATION TEST DATA");
        result.Should().NotBeNullOrEmpty();
    }

    [Theory]
    [InlineData("test1")]
    [InlineData("test2")]
    [InlineData("test3")]
    public async Task ProcessDataAsync_MultipleInvocations_WorksCorrectly(string input)
    {
        // Act
        var result = await _service.ProcessDataAsync(input);

        // Assert
        result.Should().Be($"Processed: {input.ToUpperInvariant()}");
    }

    [Fact]
    public async Task ProcessDataAsync_WithDatabaseConnection_CanConnectToPostgreSql()
    {
        // This is an example of how you might test database connectivity
        // You would typically use a database client here
        
        // Arrange & Act
        var connectionString = _fixture.PostgreSqlConnectionString;
        
        // Assert
        connectionString.Should().NotBeNullOrEmpty();
        connectionString.Should().Contain("testdb");
        connectionString.Should().Contain("testuser");
        
        _logger.LogInformation("PostgreSQL container is running at: {ConnectionString}", connectionString);
    }

    [Fact]
    public async Task ProcessDataAsync_WithRedisConnection_CanConnectToRedis()
    {
        // This is an example of how you might test Redis connectivity
        // You would typically use a Redis client here
        
        // Arrange & Act
        var connectionString = _fixture.RedisConnectionString;
        
        // Assert
        connectionString.Should().NotBeNullOrEmpty();
        
        _logger.LogInformation("Redis container is running at: {ConnectionString}", connectionString);
    }

    [Fact]
    public async Task ProcessDataAsync_LongRunningOperation_CompletesSuccessfully()
    {
        // Arrange
        var input = "long running test";

        // Act
        var startTime = DateTime.UtcNow;
        var result = await _service.ProcessDataAsync(input);
        var duration = DateTime.UtcNow - startTime;

        // Assert
        result.Should().Be("Processed: LONG RUNNING TEST");
        duration.Should().BeGreaterThan(TimeSpan.FromMilliseconds(50)); // Due to Task.Delay(100) in implementation
        
        _logger.LogInformation("Operation completed in {Duration}ms", duration.TotalMilliseconds);
    }
}