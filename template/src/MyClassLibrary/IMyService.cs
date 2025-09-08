namespace MyClassLibrary;

/// <summary>
/// Defines the contract for the MyService class.
/// </summary>
public interface IMyService
{
    /// <summary>
    /// Processes the input data asynchronously.
    /// </summary>
    /// <param name="input">The input data to process.</param>
    /// <returns>A task representing the processed data.</returns>
    /// <exception cref="ArgumentException">Thrown when input is null or empty.</exception>
    Task<string> ProcessDataAsync(string input);

    /// <summary>
    /// Validates the input data.
    /// </summary>
    /// <param name="input">The input data to validate.</param>
    /// <returns>True if the input is valid; otherwise, false.</returns>
    bool ValidateInput(string input);
}
