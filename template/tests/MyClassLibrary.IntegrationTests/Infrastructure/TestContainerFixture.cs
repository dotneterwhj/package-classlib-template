using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace MyClassLibrary.IntegrationTests.Infrastructure;

public class TestContainerFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgreSqlContainer;
    private readonly RedisContainer _redisContainer;
    
    public ServiceProvider ServiceProvider { get; private set; } = null!;
    public string PostgreSqlConnectionString => _postgreSqlContainer.GetConnectionString();
    public string RedisConnectionString => _redisContainer.GetConnectionString();

    public TestContainerFixture()
    {
        _postgreSqlContainer = new PostgreSqlBuilder()
            .WithDatabase("testdb")
            .WithUsername("testuser")
            .WithPassword("testpass")
            .WithCleanUp(true)
            .Build();

        _redisContainer = new RedisBuilder()
            .WithCleanUp(true)
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgreSqlContainer.StartAsync();
        await _redisContainer.StartAsync();

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:PostgreSql"] = PostgreSqlConnectionString,
                ["ConnectionStrings:Redis"] = RedisConnectionString
            })
            .Build();

        var services = new ServiceCollection();
        
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging(builder =>
        {
            builder.AddConfiguration(configuration.GetSection("Logging"));
            builder.AddConsole();
        });

        // Register your library services
        services.AddMyClassLibrary();

        ServiceProvider = services.BuildServiceProvider();
    }

    public async Task DisposeAsync()
    {
        ServiceProvider?.Dispose();
        await _postgreSqlContainer.StopAsync();
        await _redisContainer.StopAsync();
    }
}