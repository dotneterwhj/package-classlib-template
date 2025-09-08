#!/usr/bin/env pwsh

<#
.SYNOPSIS
    Test runner script for MyClassLibrary solution
.DESCRIPTION
    Runs all tests with coverage collection and generates reports
.PARAMETER Configuration
    Build configuration (Debug/Release). Default: Debug
.PARAMETER Filter
    Test filter expression
.PARAMETER Coverage
    Generate coverage report
.PARAMETER UnitTestsOnly
    Run only unit tests
.PARAMETER IntegrationTestsOnly
    Run only integration tests
#>

[CmdletBinding()]
param(
    [Parameter()]
    [ValidateSet('Debug', 'Release')]
    [string] $Configuration = 'Debug',
    
    [Parameter()]
    [string] $Filter = '',
    
    [Parameter()]
    [switch] $Coverage,
    
    [Parameter()]
    [switch] $UnitTestsOnly,
    
    [Parameter()]
    [switch] $IntegrationTestsOnly
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

Write-Host "🧪 Running tests for MyClassLibrary" -ForegroundColor Green
Write-Host "Configuration: $Configuration" -ForegroundColor Gray

try {
    Push-Location $root

    # Clean previous test results
    Remove-Item -Path "coverage", "TestResults" -Recurse -Force -ErrorAction SilentlyContinue
    New-Item -ItemType Directory -Path "coverage" -Force | Out-Null

    # Build solution first
    Write-Host "🔨 Building solution..." -ForegroundColor Yellow
    dotnet build --configuration $Configuration --verbosity minimal
    if ($LASTEXITCODE -ne 0) { throw "Build failed" }

    $testArgs = @(
        "--configuration", $Configuration
        "--no-build"
        "--verbosity", "normal"
    )

    if ($Coverage) {
        $testArgs += "--collect:XPlat Code Coverage"
        $testArgs += "--results-directory"
        $testArgs += "./coverage"
    }

    if ($Filter) {
        $testArgs += "--filter"
        $testArgs += $Filter
    }

    # Run unit tests
    if (!$IntegrationTestsOnly) {
        Write-Host "🧪 Running unit tests..." -ForegroundColor Yellow
        $unitTestArgs = $testArgs + @("tests/MyClassLibrary.UnitTests/MyClassLibrary.UnitTests.csproj")
        & dotnet test @unitTestArgs
        if ($LASTEXITCODE -ne 0) { throw "Unit tests failed" }
    }

    # Run integration tests
    if (!$UnitTestsOnly) {
        Write-Host "🔧 Running integration tests..." -ForegroundColor Yellow
        $integrationTestArgs = $testArgs + @("tests/MyClassLibrary.IntegrationTests/MyClassLibrary.IntegrationTests.csproj")
        & dotnet test @integrationTestArgs
        if ($LASTEXITCODE -ne 0) { throw "Integration tests failed" }
    }

    if ($Coverage) {
        Write-Host "📊 Generating coverage report..." -ForegroundColor Yellow
        
        # Install reportgenerator if not present
        if (!(Get-Command reportgenerator -ErrorAction SilentlyContinue)) {
            dotnet tool install -g dotnet-reportgenerator-globaltool
        }

        # Generate HTML report
        $coverageFiles = Get-ChildItem -Path "coverage" -Recurse -Filter "coverage.cobertura.xml" | ForEach-Object { $_.FullName }
        if ($coverageFiles) {
            $coverageArg = ($coverageFiles -join ";")
            reportgenerator -reports:$coverageArg -targetdir:coverage/report -reporttypes:"Html;TextSummary"
            
            Write-Host "📊 Coverage report generated at: coverage/report/index.html" -ForegroundColor Green
            
            # Display summary
            $summaryFile = "coverage/report/Summary.txt"
            if (Test-Path $summaryFile) {
                Write-Host "`n📈 Coverage Summary:" -ForegroundColor Cyan
                Get-Content $summaryFile | Write-Host
            }
        }
    }

    Write-Host "✅ All tests passed!" -ForegroundColor Green

} catch {
    Write-Host "❌ Tests failed: $_" -ForegroundColor Red
    exit 1
} finally {
    Pop-Location
}