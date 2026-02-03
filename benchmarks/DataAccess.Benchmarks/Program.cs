using BenchmarkDotNet.Running;
using Dapper;

namespace DataAccess.Benchmarks;

internal static class Program
{
    private static int Main(string[] args)
    {
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

        var (options, benchmarkArgs, error) = AppOptionsParser.Parse(args);
        if (!string.IsNullOrWhiteSpace(error))
        {
            Console.Error.WriteLine(error);
            return 1;
        }

        if (options.ShowHelp)
        {
            Console.WriteLine(AppOptionsParser.HelpText);
            return 0;
        }

        var connectionString = options.ConnectionString ?? Environment.GetEnvironmentVariable("BENCHMARK_DB");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.Error.WriteLine("Defina BENCHMARK_DB ou passe --connection para continuar.");
            return 2;
        }

        Environment.SetEnvironmentVariable("BENCHMARK_DB", connectionString);

        if (options.Seed)
        {
            DbSeeder.Seed(connectionString, options.SeedCount, options.Reset);
            return 0;
        }

        BenchmarkEnvironment.ValidateDataset(connectionString, options.MinimumRowCount);
        BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(benchmarkArgs);
        return 0;
    }
}
