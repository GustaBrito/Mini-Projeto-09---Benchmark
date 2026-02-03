namespace DataAccess.Benchmarks;

internal static class BenchmarkEnvironment
{
    public static void ValidateDataset(string connectionString, int minimumRows)
    {
        var total = BenchmarkData.GetCount(connectionString);
        if (total < minimumRows)
        {
            throw new InvalidOperationException($"Dataset insuficiente. Esperado >= {minimumRows}, encontrado {total}.");
        }
    }

    public static string GetConnectionStringOrThrow()
    {
        var connectionString = Environment.GetEnvironmentVariable("BENCHMARK_DB");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Defina BENCHMARK_DB antes de rodar os benchmarks.");
        }

        return connectionString;
    }
}
