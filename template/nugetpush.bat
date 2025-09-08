chcp 65001
dotnet pack -c Release
dotnet nuget push -s https://nuget.nailao.space:20443/v3/index.json -k sQjvYTTgWUPoFwRvmpoUnxzyXMmJQ2D6 .\nupkg\*.nupkg
dotnet nuget push -s https://nuget.nailao.space:20443/v3/index.json -k sQjvYTTgWUPoFwRvmpoUnxzyXMmJQ2D6  .\nupkg\*.snupkg
del .\nupkg\*.nupkg
del .\nupkg\*.snupkg