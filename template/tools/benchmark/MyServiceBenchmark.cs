using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MyClassLibrary;

namespace Benchmark;

[MemoryDiagnoser]
[SimpleJob]
public class MyServiceBenchmark
{
    private IMyService _service = null!;
    private readonly string _testData = "benchmark test data";

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ILogger<MyService>>(NullLogger<MyService>.Instance);
        services.AddMyClassLibrary();
        
        var serviceProvider = services.BuildServiceProvider();
        _service = serviceProvider.GetRequiredService<IMyService>();
    }

    [Benchmark]
    public async Task<string> ProcessDataAsync()
    {
        return await _service.ProcessDataAsync(_testData);
    }

    [Benchmark]
    [Arguments("valid input")]
    [Arguments("ab")]
    [Arguments("")]
    public bool ValidateInput(string input)
    {
        return _service.ValidateInput(input);
    }

    [Benchmark]
    public async Task<bool> ValidateAndProcessAsync()
    {
        if (_service.ValidateInput(_testData))
        {
            await _service.ProcessDataAsync(_testData);
            return true;
        }
        return false;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        BenchmarkRunner.Run<MyServiceBenchmark>();
    }
}