chcp 65001
dotnet pack -c Release
move .\nupkg\*.nupkg D:\Nuget\local\
move .\nupkg\*.snupkg D:\Nuget\local\