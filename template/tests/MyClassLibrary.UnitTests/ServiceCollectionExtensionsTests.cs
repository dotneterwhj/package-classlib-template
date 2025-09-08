using Microsoft.Extensions.DependencyInjection;

namespace MyClassLibrary.UnitTests;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddMyClassLibrary_RegistersServices_Successfully()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddMyClassLibrary();

        // Assert
        result.Should().BeSameAs(services);
        
        var serviceProvider = services.BuildServiceProvider();
        var myService = serviceProvider.GetService<IMyService>();
        
        myService.Should().NotBeNull();
        myService.Should().BeOfType<MyService>();
    }

    [Fact]
    public void AddMyClassLibrary_RegistersAsSingleton()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddMyClassLibrary();

        // Act
        var serviceProvider = services.BuildServiceProvider();
        var instance1 = serviceProvider.GetRequiredService<IMyService>();
        var instance2 = serviceProvider.GetRequiredService<IMyService>();

        // Assert
        instance1.Should().BeSameAs(instance2);
    }
}