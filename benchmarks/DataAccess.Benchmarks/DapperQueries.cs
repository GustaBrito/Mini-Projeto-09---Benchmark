using Dapper;
using Npgsql;

namespace DataAccess.Benchmarks;

internal sealed class DapperQueries
{
    private readonly string _connectionString;

    public DapperQueries(string connectionString)
    {
        _connectionString = connectionString;
    }

    public TransactionRecord? GetById(int id)
    {
        const string sql = "select id, name, amount, created_at, status from transactions where id = @id";
        using var connection = new NpgsqlConnection(_connectionString);
        return connection.QuerySingleOrDefault<TransactionRecord>(sql, new { id });
    }

    public List<TransactionRecord> GetPaged(int pageNumber, int pageSize)
    {
        const string sql = """
select id, name, amount, created_at, status
from transactions
order by id
limit @pageSize offset @offset
""";
        var offset = (pageNumber - 1) * pageSize;
        using var connection = new NpgsqlConnection(_connectionString);
        return connection.Query<TransactionRecord>(sql, new { offset, pageSize }).AsList();
    }

    public List<TransactionRecord> FilterByStatus(int status, int pageSize)
    {
        const string sql = """
select id, name, amount, created_at, status
from transactions
where status = @status
order by id
limit @pageSize
""";
        using var connection = new NpgsqlConnection(_connectionString);
        return connection.Query<TransactionRecord>(sql, new { status, pageSize }).AsList();
    }
}
