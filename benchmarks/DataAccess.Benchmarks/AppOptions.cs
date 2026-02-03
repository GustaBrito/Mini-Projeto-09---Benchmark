using System.Globalization;

namespace DataAccess.Benchmarks;

internal sealed record AppOptions(
    bool ShowHelp,
    bool Seed,
    bool Reset,
    int SeedCount,
    string? ConnectionString,
    int MinimumRowCount);

internal static class AppOptionsParser
{
    public const string HelpText = """
Uso:
  dotnet run --project benchmarks/DataAccess.Benchmarks -- --seed --count 10000 --connection "Host=localhost;Port=5432;Database=benchmarks;Username=postgres;Password=postgres"
  dotnet run --project benchmarks/DataAccess.Benchmarks -- --connection "..." --filter *

Opções:
  --seed               Cria/expande o dataset.
  --reset              Limpa a tabela antes do seed.
  --count <int>        Quantidade de registros para o seed (padrão: 10000).
  --min <int>          Quantidade mínima exigida para rodar benchmarks (padrão: 10000).
  --connection <str>   Connection string do PostgreSQL.
  --help, -h           Mostra esta ajuda.

Alternativa:
  Defina a variável de ambiente BENCHMARK_DB com a connection string.
""";

    public static (AppOptions Options, string[] BenchmarkArgs, string? Error) Parse(string[] args)
    {
        var benchmarkArgs = new List<string>();
        var seed = false;
        var reset = false;
        var showHelp = false;
        var seedCount = 10_000;
        var minimumRows = 10_000;
        string? connectionString = null;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "--seed":
                    seed = true;
                    break;
                case "--reset":
                    reset = true;
                    break;
                case "--count" when i + 1 < args.Length:
                    if (!TryParseInt(args[++i], out seedCount))
                    {
                        return (Default(), Array.Empty<string>(), "Valor inválido para --count.");
                    }
                    break;
                case "--min" when i + 1 < args.Length:
                    if (!TryParseInt(args[++i], out minimumRows))
                    {
                        return (Default(), Array.Empty<string>(), "Valor inválido para --min.");
                    }
                    break;
                case "--connection" when i + 1 < args.Length:
                    connectionString = args[++i];
                    break;
                case "--help":
                case "-h":
                    showHelp = true;
                    break;
                default:
                    benchmarkArgs.Add(arg);
                    break;
            }
        }

        var options = new AppOptions(showHelp, seed, reset, seedCount, connectionString, minimumRows);
        return (options, benchmarkArgs.ToArray(), null);
    }

    private static bool TryParseInt(string value, out int result)
        => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);

    private static AppOptions Default()
        => new(false, false, false, 10_000, null, 10_000);
}
