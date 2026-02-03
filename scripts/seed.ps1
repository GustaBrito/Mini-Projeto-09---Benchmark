param(
    [int]$Count = 50000,
    [switch]$Reset,
    [string]$Connection
)

if (-not [string]::IsNullOrWhiteSpace($Connection)) {
    $env:BENCHMARK_DB = $Connection
}

$resetArg = ""
if ($Reset) {
    $resetArg = "--reset"
}

dotnet run --project .\benchmarks\DataAccess.Benchmarks -- --seed --count $Count $resetArg
