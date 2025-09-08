using Microsoft.Extensions.Logging;

namespace MyClassLibrary;

/// <summary>
/// A sample service class demonstrating best practices for class library development.
/// </summary>
public class MyService : IMyService
{
    private readonly ILogger<MyService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="MyService"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public MyService(ILogger<MyService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<string> ProcessDataAsync(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException("Input cannot be null or empty.", nameof(input));
        }

        _logger.LogInformation("Processing data with input: {Input}", input);

        try
        {
            // Simulate some async processing
            await Task.Delay(100).ConfigureAwait(false);

            var result = $"Processed: {input.ToUpperInvariant()}";

            _logger.LogInformation("Data processing completed successfully");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while processing data");
            throw;
        }
    }

    /// <inheritdoc />
    public bool ValidateInput(string input)
    {
        _logger.LogDebug("Validating input: {Input}", input);

        var isValid = !string.IsNullOrWhiteSpace(input) && input.Length >= 3;

        _logger.LogDebug("Input validation result: {IsValid}", isValid);

        return isValid;
    }
}
