# MyClassLibrary

A comprehensive .NET class library template designed for professional development, testing, and deployment workflows.

[![CI](https://github.com/yourusername/MyClassLibrary/actions/workflows/ci.yml/badge.svg)](https://github.com/yourusername/MyClassLibrary/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/MyClassLibrary.svg)](https://www.nuget.org/packages/MyClassLibrary/)
[![Coverage](https://codecov.io/gh/yourusername/MyClassLibrary/branch/main/graph/badge.svg)](https://codecov.io/gh/yourusername/MyClassLibrary)

## 🚀 Features

- **Modern .NET Development**: Targets .NET 8.0 and .NET 6.0 with latest C# language features
- **Comprehensive Testing**: Unit tests with xUnit, integration tests with Testcontainers
- **Quality Assurance**: Code analysis, StyleCop, EditorConfig, and automated quality gates
- **CI/CD Pipeline**: GitHub Actions for automated testing, packaging, and deployment
- **Debug Tools**: Console application and benchmarking tools for development and troubleshooting
- **Source Link**: Full debugging support with source code navigation
- **Documentation**: XML documentation and comprehensive README

## 📦 Installation

```bash
dotnet add package MyClassLibrary
```

## 🛠️ Usage

### Basic Usage

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyClassLibrary;

// Register services
services.AddMyClassLibrary();
services.AddLogging();

// Use the service
var serviceProvider = services.BuildServiceProvider();
var myService = serviceProvider.GetRequiredService<IMyService>();

// Process data
var result = await myService.ProcessDataAsync("hello world");
Console.WriteLine(result); // Output: "Processed: HELLO WORLD"

// Validate input
var isValid = myService.ValidateInput("test");
Console.WriteLine(isValid); // Output: True
```

### Dependency Injection

The library provides extension methods for easy service registration:

```csharp
services.AddMyClassLibrary();
```

## 🏗️ Development

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/) (for integration tests)
- [PowerShell](https://github.com/PowerShell/PowerShell) (for build scripts)

### Building

```bash
# Build the solution
dotnet build

# Or use the PowerShell script with more options
./scripts/build.ps1 -Configuration Release -Pack
```

### Testing

```bash
# Run all tests
dotnet test

# Run tests with coverage
./scripts/test.ps1 -Coverage

# Run only unit tests
./scripts/test.ps1 -UnitTestsOnly

# Run only integration tests  
./scripts/test.ps1 -IntegrationTestsOnly
```

### Debugging

Use the console application for debugging:

```bash
dotnet run --project tools/ConsoleApp
```

Run benchmarks:

```bash
dotnet run --project tools/benchmark --configuration Release
```

## 🧪 Testing Strategy

### Unit Tests
- **Framework**: xUnit with FluentAssertions
- **Mocking**: NSubstitute
- **Coverage**: Comprehensive test coverage with detailed reporting
- **Location**: `tests/MyClassLibrary.UnitTests/`

### Integration Tests
- **Framework**: xUnit with Testcontainers
- **Containers**: PostgreSQL, Redis, SQL Server support
- **Real Dependencies**: Tests against actual database and cache instances
- **Location**: `tests/MyClassLibrary.IntegrationTests/`

### Quality Gates
- All tests must pass
- Code coverage thresholds enforced
- Static code analysis with zero warnings
- Security scanning included

## 📊 Quality Assurance

### Code Analysis
- **StyleCop Analyzers**: Consistent code style enforcement
- **EditorConfig**: Cross-IDE formatting rules
- **Roslyn Analyzers**: Built-in .NET code quality rules
- **Security Analysis**: Automated security vulnerability detection

### Continuous Integration
- **GitHub Actions**: Automated builds, tests, and deployments
- **Multi-target**: Tests against multiple .NET versions
- **Package Publishing**: Automatic NuGet package deployment
- **Code Coverage**: Integrated with Codecov

## 📦 Packaging & Deployment

### NuGet Package Features
- **Symbol Packages**: Full debugging support with source stepping
- **Source Link**: GitHub source code integration
- **Multi-targeting**: Supports .NET 8.0 and .NET 6.0
- **Semantic Versioning**: Automated version management

### Release Process
1. Create a release tag (e.g., `v1.2.3`)
2. GitHub Actions automatically builds and tests
3. NuGet package is published to nuget.org
4. Release notes are generated

## 📁 Project Structure

```
MyClassLibrary/
├── src/
│   └── MyClassLibrary/           # Main library project
├── tests/
│   ├── MyClassLibrary.UnitTests/ # Unit tests
│   └── MyClassLibrary.IntegrationTests/ # Integration tests
├── tools/
│   ├── ConsoleApp/              # Debug console application
│   └── benchmark/               # Performance benchmarks
├── scripts/
│   ├── build.ps1               # Build automation
│   └── test.ps1                # Test automation
├── .github/workflows/          # CI/CD pipelines
├── docs/                       # Documentation
└── artifacts/                  # Build outputs
```

## 🔧 Configuration Files

- **Directory.Build.props**: Global MSBuild properties
- **Directory.Packages.props**: Centralized package version management
- **CodeAnalysis.ruleset**: Code analysis rules
- **.editorconfig**: Code formatting rules
- **nuget.config**: NuGet package sources

## 🐛 Debugging & Troubleshooting

### Debug Tools
1. **Console Application** (`tools/ConsoleApp`): Interactive testing and debugging
2. **Benchmarks** (`tools/benchmark`): Performance analysis with BenchmarkDotNet
3. **Unit Tests**: Fast feedback loop for development
4. **Integration Tests**: End-to-end testing with real dependencies

### Common Issues
- **Docker not running**: Integration tests require Docker for Testcontainers
- **NuGet restore fails**: Check nuget.config and network connectivity
- **Build warnings**: Review CodeAnalysis.ruleset and fix code issues

## 📋 Development Workflow

### For New Features
1. Create feature branch from `develop`
2. Implement feature with tests
3. Run `./scripts/test.ps1 -Coverage` to ensure quality
4. Create pull request to `develop`
5. CI/CD pipeline validates changes
6. Merge to `main` for release

### For Bug Fixes
1. Create hotfix branch from `main`
2. Fix issue and add regression tests
3. Create pull request to `main`
4. Emergency deployment if critical

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes with tests
4. Ensure all quality gates pass
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

- **Issues**: [GitHub Issues](https://github.com/yourusername/MyClassLibrary/issues)
- **Discussions**: [GitHub Discussions](https://github.com/yourusername/MyClassLibrary/discussions)
- **Wiki**: [Project Wiki](https://github.com/yourusername/MyClassLibrary/wiki)

## 🎯 Roadmap

- [ ] Additional integration test examples
- [ ] Performance optimization
- [ ] More comprehensive documentation
- [ ] Community contributions welcome

---

Built with ❤️ using modern .NET practices and comprehensive testing strategies.