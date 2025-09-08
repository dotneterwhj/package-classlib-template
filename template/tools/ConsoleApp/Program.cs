using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyClassLibrary;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddCommandLine(args)
    .Build();

var services = new ServiceCollection();

// Add logging
services.AddLogging(builder =>
{
    builder.AddConfiguration(configuration.GetSection("Logging"));
    builder.AddConsole();
});

// Add configuration
services.AddSingleton<IConfiguration>(configuration);

// Add library services
services.AddMyClassLibrary();

var serviceProvider = services.BuildServiceProvider();
var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

try
{
    logger.LogInformation("Starting debug console application...");

    var myService = serviceProvider.GetRequiredService<IMyService>();

    // Test basic functionality
    await TestBasicFunctionality(myService, logger);

    // Test validation
    await TestValidation(myService, logger);

    // Test error handling
    await TestErrorHandling(myService, logger);

    logger.LogInformation("Debug console application completed successfully.");
}
catch (Exception ex)
{
    logger.LogError(ex, "An error occurred in the debug console application");
    return 1;
}

return 0;

static async Task TestBasicFunctionality(IMyService service, ILogger logger)
{
    logger.LogInformation("=== Testing Basic Functionality ===");
    
    var testInputs = new[] { "hello", "world", "test123" };
    
    foreach (var input in testInputs)
    {
        try
        {
            var result = await service.ProcessDataAsync(input);
            logger.LogInformation("Input: '{Input}' -> Result: '{Result}'", input, result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error processing input: {Input}", input);
        }
    }
}

static async Task TestValidation(IMyService service, ILogger logger)
{
    logger.LogInformation("=== Testing Validation ===");
    
    var testInputs = new[] { "valid", "ab", "", "   ", "another valid input" };
    
    foreach (var input in testInputs)
    {
        var isValid = service.ValidateInput(input);
        logger.LogInformation("Input: '{Input}' -> Valid: {IsValid}", input, isValid);
    }
}

static async Task TestErrorHandling(IMyService service, ILogger logger)
{
    logger.LogInformation("=== Testing Error Handling ===");
    
    try
    {
        await service.ProcessDataAsync(null!);
        logger.LogWarning("Expected ArgumentException was not thrown for null input");
    }
    catch (ArgumentException ex)
    {
        logger.LogInformation("Successfully caught ArgumentException: {Message}", ex.Message);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Unexpected exception type caught");
    }

    try
    {
        await service.ProcessDataAsync("");
        logger.LogWarning("Expected ArgumentException was not thrown for empty input");
    }
    catch (ArgumentException ex)
    {
        logger.LogInformation("Successfully caught ArgumentException: {Message}", ex.Message);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Unexpected exception type caught");
    }
}