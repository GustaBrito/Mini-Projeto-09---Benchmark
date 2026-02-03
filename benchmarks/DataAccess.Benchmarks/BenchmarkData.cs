using Dapper;
using Npgsql;

namespace DataAccess.Benchmarks;

internal static class BenchmarkData
{
    public static int GetCount(string connectionString)
    {
        const string sql = "select count(1) from transactions";
        using var connection = new NpgsqlConnection(connectionString);
        return connection.ExecuteScalar<int>(sql);
    }

    public static int GetMaxId(string connectionString)
    {
        const string sql = "select coalesce(max(id), 0) from transactions";
        using var connection = new NpgsqlConnection(connectionString);
        return connection.ExecuteScalar<int>(sql);
    }

    public static int GetRepresentativeId(string connectionString)
    {
        var maxId = GetMaxId(connectionString);
        if (maxId <= 0)
        {
            return 1;
        }

        var candidate = maxId / 2;
        return candidate == 0 ? 1 : candidate;
    }
}
