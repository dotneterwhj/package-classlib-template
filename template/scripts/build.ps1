#!/usr/bin/env pwsh

<#
.SYNOPSIS
    Build script for MyClassLibrary solution
.DESCRIPTION
    This script handles building, testing, and packaging the solution with comprehensive quality checks.
.PARAMETER Configuration
    Build configuration (Debug/Release). Default: Release
.PARAMETER SkipTests
    Skip running tests
.PARAMETER Pack
    Create NuGet packages
.PARAMETER Clean
    Clean build artifacts before building
#>

[CmdletBinding()]
param(
    [Parameter()]
    [ValidateSet('Debug', 'Release')]
    [string] $Configuration = 'Release',
    
    [Parameter()]
    [switch] $SkipTests,
    
    [Parameter()]
    [switch] $Pack,
    
    [Parameter()]
    [switch] $Clean
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

Write-Host "🏗️ Building MyClassLibrary solution" -ForegroundColor Green
Write-Host "Root directory: $root" -ForegroundColor Gray
Write-Host "Configuration: $Configuration" -ForegroundColor Gray

try {
    # Change to root directory
    Push-Location $root

    # Clean if requested
    if ($Clean) {
        Write-Host "🧹 Cleaning build artifacts..." -ForegroundColor Yellow
        dotnet clean --verbosity minimal
        Remove-Item -Path "artifacts", "coverage", "TestResults" -Recurse -Force -ErrorAction SilentlyContinue
    }

    # Restore dependencies
    Write-Host "📦 Restoring dependencies..." -ForegroundColor Yellow
    dotnet restore --verbosity minimal
    if ($LASTEXITCODE -ne 0) { throw "Restore failed" }

    # Build solution
    Write-Host "🔨 Building solution..." -ForegroundColor Yellow
    dotnet build --configuration $Configuration --no-restore --verbosity minimal
    if ($LASTEXITCODE -ne 0) { throw "Build failed" }

    if (!$SkipTests) {
        # Create coverage directory
        New-Item -ItemType Directory -Path "coverage" -Force | Out-Null

        # Run unit tests
        Write-Host "🧪 Running unit tests..." -ForegroundColor Yellow
        dotnet test tests/MyClassLibrary.UnitTests/MyClassLibrary.UnitTests.csproj `
            --configuration $Configuration `
            --no-build `
            --verbosity normal `
            --collect:"XPlat Code Coverage" `
            --results-directory ./coverage
        if ($LASTEXITCODE -ne 0) { throw "Unit tests failed" }

        # Run integration tests
        Write-Host "🔧 Running integration tests..." -ForegroundColor Yellow
        dotnet test tests/MyClassLibrary.IntegrationTests/MyClassLibrary.IntegrationTests.csproj `
            --configuration $Configuration `
            --no-build `
            --verbosity normal `
            --collect:"XPlat Code Coverage" `
            --results-directory ./coverage
        if ($LASTEXITCODE -ne 0) { throw "Integration tests failed" }

        Write-Host "✅ All tests passed!" -ForegroundColor Green
    }

    # Pack if requested
    if ($Pack) {
        Write-Host "📦 Creating NuGet packages..." -ForegroundColor Yellow
        New-Item -ItemType Directory -Path "artifacts" -Force | Out-Null
        
        dotnet pack src/MyClassLibrary/MyClassLibrary.csproj `
            --configuration $Configuration `
            --no-build `
            --include-symbols `
            --include-source `
            --output ./artifacts
        if ($LASTEXITCODE -ne 0) { throw "Pack failed" }

        Write-Host "📦 NuGet packages created successfully!" -ForegroundColor Green
        Get-ChildItem -Path "artifacts" -Filter "*.nupkg" | ForEach-Object {
            Write-Host "   📄 $($_.Name)" -ForegroundColor Gray
        }
    }

    Write-Host "🎉 Build completed successfully!" -ForegroundColor Green

} catch {
    Write-Host "❌ Build failed: $_" -ForegroundColor Red
    exit 1
} finally {
    Pop-Location
}