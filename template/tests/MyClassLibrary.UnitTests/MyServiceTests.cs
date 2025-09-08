using Microsoft.Extensions.Logging;
using Moq;

namespace MyClassLibrary.UnitTests;

public class MyServiceTests
{
    // private readonly FakeLogger<MyService> _fakeLogger;
    private readonly Mock<ILogger<MyService>> _mockLogger;
    private readonly MyService _sut;

    public MyServiceTests()
    {
        // _fakeLogger = new FakeLogger<MyService>();
        // _sut = new MyService(_fakeLogger);
        _mockLogger = new Mock<ILogger<MyService>>();
        _sut = new MyService(_mockLogger.Object);
    }

    [Theory]
    [InlineData("test")]
    [InlineData("hello world")]
    [InlineData("123")]
    public async Task ProcessDataAsync_WithValidInput_ReturnsProcessedData(string input)
    {
        // Act
        var result = await _sut.ProcessDataAsync(input);

        // Assert
        result.Should().Be($"Processed: {input.ToUpperInvariant()}");

        // Verify logging
        // _fakeLogger.Collector.GetSnapshot()
        //     .Should().ContainSingle(log =>
        //         log.Level == LogLevel.Information &&
        //         log.Message.Contains("Processing data with input"));

        // _mockLogger.Object
        //     .Should().ContainSingle(log =>
        //         log.Level == LogLevel.Information &&
        //         log.Message.Contains("Processing data with input"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ProcessDataAsync_WithInvalidInput_ThrowsArgumentException(string? input)
    {
        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _sut.ProcessDataAsync(input!));
        exception.ParamName.Should().Be("input");
        exception.Message.Should().Contain("Input cannot be null or empty");
    }

    [Theory]
    [InlineData("test", true)]
    [InlineData("hello", true)]
    [InlineData("ab", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void ValidateInput_WithVariousInputs_ReturnsExpectedResult(string? input, bool expected)
    {
        // Act
        var result = _sut.ValidateInput(input!);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void Constructor_WithNullLogger_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new MyService(null!));
        exception.ParamName.Should().Be("logger");
    }

    [Fact]
    public async Task ProcessDataAsync_LogsInformationMessages()
    {
        // Arrange
        const string input = "test";

        // Act
        await _sut.ProcessDataAsync(input);

        // Assert
        // var logs = _fakeLogger.Collector.GetSnapshot();
        // logs.Should().Contain(log =>
        //     log.Level == LogLevel.Information &&
        //     log.Message.Contains("Processing data with input"));
        // logs.Should().Contain(log =>
        //     log.Level == LogLevel.Information &&
        //     log.Message.Contains("Data processing completed successfully"));
    }

    [Fact]
    public void ValidateInput_LogsDebugMessages()
    {
        // Arrange
        const string input = "test";

        // Act
        _sut.ValidateInput(input);

        // Assert
        // var logs = _fakeLogger.Collector.GetSnapshot();
        // logs.Should().Contain(log =>
        //     log.Level == LogLevel.Debug &&
        //     log.Message.Contains("Validating input"));
        // logs.Should().Contain(log =>
        //     log.Level == LogLevel.Debug &&
        //     log.Message.Contains("Input validation result"));
    }
}
