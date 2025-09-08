# Development Guide

This guide covers the development workflow, best practices, and tools for contributing to MyClassLibrary.

## 🏗️ Development Environment Setup

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (required)
- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) (for multi-targeting)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (for integration tests)
- [PowerShell 7+](https://github.com/PowerShell/PowerShell/releases) (recommended)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) (recommended)

### IDE Setup

#### Visual Studio 2022
1. Install with ".NET desktop development" and "ASP.NET and web development" workloads
2. Install extensions:
   - SonarLint for Visual Studio
   - CodeMaid
   - Trailing Whitespace Visualizer

#### VS Code
1. Install recommended extensions (see `.vscode/extensions.json`)
2. Extensions will be automatically suggested when opening the project

### Initial Setup
```bash
# Clone the repository
git clone https://github.com/yourusername/MyClassLibrary.git
cd MyClassLibrary

# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run tests to ensure everything works
./scripts/test.ps1 -Coverage
```

## 🔄 Development Workflow

### Branching Strategy

We follow **Git Flow** branching strategy:

- `main`: Production-ready code
- `develop`: Integration branch for features
- `feature/*`: Feature development branches
- `release/*`: Release preparation branches
- `hotfix/*`: Emergency fixes for production

### Feature Development

1. **Create Feature Branch**
   ```bash
   git checkout develop
   git pull origin develop
   git checkout -b feature/your-feature-name
   ```

2. **Implement Feature**
   - Write failing tests first (TDD approach)
   - Implement the feature
   - Ensure all tests pass
   - Update documentation

3. **Quality Checks**
   ```bash
   # Run full test suite with coverage
   ./scripts/test.ps1 -Coverage
   
   # Build and pack
   ./scripts/build.ps1 -Configuration Release -Pack
   ```

4. **Create Pull Request**
   - Push to your feature branch
   - Create PR to `develop` branch
   - Fill out PR template
   - Wait for CI/CD checks and reviews

### Code Standards

#### Coding Conventions
- Follow [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/inside-a-program/coding-conventions)
- Use EditorConfig settings (configured in `.editorconfig`)
- Follow StyleCop rules (configured in `CodeAnalysis.ruleset`)

#### Naming Conventions
- **Classes**: PascalCase (`MyService`)
- **Interfaces**: PascalCase with 'I' prefix (`IMyService`)
- **Methods**: PascalCase (`ProcessDataAsync`)
- **Properties**: PascalCase (`IsValid`)
- **Fields**: camelCase with underscore prefix (`_logger`)
- **Parameters**: camelCase (`input`)
- **Local variables**: camelCase (`result`)

#### File Organization
```csharp
// File header (optional)
using System;
using Microsoft.Extensions.Logging;

namespace MyClassLibrary;

/// <summary>
/// XML documentation for public APIs
/// </summary>
public class MyService : IMyService
{
    private readonly ILogger<MyService> _logger;

    public MyService(ILogger<MyService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // Methods implementation
}
```

## 🧪 Testing Guidelines

### Test Structure
Follow the **AAA** pattern:
- **Arrange**: Set up test data and dependencies
- **Act**: Execute the code under test
- **Assert**: Verify the results

### Unit Tests
```csharp
[Fact]
public async Task ProcessDataAsync_WithValidInput_ReturnsProcessedData()
{
    // Arrange
    var input = "test data";
    var expectedResult = "Processed: TEST DATA";

    // Act
    var result = await _sut.ProcessDataAsync(input);

    // Assert
    result.Should().Be(expectedResult);
}
```

### Integration Tests
```csharp
public class MyServiceIntegrationTests : IClassFixture<TestContainerFixture>
{
    private readonly TestContainerFixture _fixture;

    public MyServiceIntegrationTests(TestContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task ProcessDataAsync_WithDatabase_WorksCorrectly()
    {
        // Test with real database using Testcontainers
    }
}
```

### Test Naming
- Use descriptive names: `MethodName_Scenario_ExpectedBehavior`
- Examples:
  - `ProcessDataAsync_WithNullInput_ThrowsArgumentNullException`
  - `ValidateInput_WithValidData_ReturnsTrue`
  - `Constructor_WithNullLogger_ThrowsArgumentNullException`

## 🛠️ Build & Deployment

### Local Build
```bash
# Debug build
dotnet build

# Release build  
dotnet build --configuration Release

# With PowerShell script (recommended)
./scripts/build.ps1 -Configuration Release -Pack -Clean
```

### Testing
```bash
# Run all tests
dotnet test

# With coverage and detailed reporting
./scripts/test.ps1 -Coverage

# Run specific test project
dotnet test tests/MyClassLibrary.UnitTests/
```

### Package Creation
```bash
# Create NuGet package
dotnet pack --configuration Release

# Or use build script
./scripts/build.ps1 -Pack
```

## 🔍 Debugging

### Debug Console Application
```bash
cd tools/ConsoleApp
dotnet run
```

The console app provides:
- Interactive testing of library functions
- Error reproduction scenarios
- Performance testing capabilities

### Benchmarks
```bash
cd tools/benchmark
dotnet run --configuration Release
```

### Debugging Tests
- Set breakpoints in test methods
- Use `dotnet test --logger "console;verbosity=detailed"` for detailed output
- For integration tests, containers will be automatically managed

## 📊 Quality Gates

### Automated Checks (CI/CD)
- ✅ **Build**: Solution must build without errors
- ✅ **Tests**: All unit and integration tests must pass
- ✅ **Coverage**: Minimum 80% code coverage
- ✅ **Analysis**: No code analysis warnings
- ✅ **Security**: No high/critical security vulnerabilities
- ✅ **Performance**: Benchmarks within acceptable ranges

### Manual Checks
- Code review by at least one team member
- Documentation updates for new features
- CHANGELOG.md updates for notable changes

## 🚀 Deployment Process

### Development Deployment
1. Push to `develop` branch
2. CI builds and tests automatically
3. Packages are created as artifacts
4. Can be deployed to staging environments

### Production Deployment
1. Create release branch from `develop`
2. Update version numbers and changelog
3. Merge to `main` via PR
4. Create GitHub release with tag (e.g., `v1.2.3`)
5. CI automatically publishes to NuGet.org

### Hotfix Deployment
1. Create hotfix branch from `main`
2. Fix the issue with tests
3. Update version and changelog
4. Merge to `main` via PR
5. Create emergency release

## 🔧 Troubleshooting

### Common Issues

#### Docker Issues
```bash
# Ensure Docker is running
docker --version

# Pull required images for tests
docker pull postgres:latest
docker pull redis:latest
```

#### Build Issues
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

#### Test Issues
```bash
# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"

# Check for container issues
docker ps -a
```

### Debug Tips
1. **Use logging extensively** - The library uses structured logging
2. **Write failing tests first** - Helps clarify requirements
3. **Use the debug console app** - Great for manual testing
4. **Check CI/CD logs** - Often shows issues not visible locally

## 📚 Resources

- [.NET API Guidelines](https://github.com/Microsoft/api-guidelines/blob/vNext/Guidelines.md)
- [xUnit Documentation](https://xunit.net/)
- [Testcontainers Documentation](https://testcontainers.org/)
- [FluentAssertions Documentation](https://fluentassertions.com/)
- [BenchmarkDotNet Documentation](https://benchmarkdotnet.org/)

## 🤝 Contributing

1. **Fork** the repository
2. **Create** a feature branch
3. **Follow** coding standards and testing guidelines
4. **Ensure** all quality gates pass
5. **Submit** a pull request with clear description
6. **Respond** to code review feedback promptly

Thank you for contributing to MyClassLibrary! 🎉