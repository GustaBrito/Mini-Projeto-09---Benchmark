param(
    [string]$Filter = "*",
    [int]$Min = 10000,
    [string]$Connection,
    [string]$Configuration = "Release"
)

if (-not [string]::IsNullOrWhiteSpace($Connection)) {
    $env:BENCHMARK_DB = $Connection
}

dotnet run -c $Configuration --project .\benchmarks\DataAccess.Benchmarks -- --min $Min --filter $Filter
