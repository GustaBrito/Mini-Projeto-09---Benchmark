using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Benchmarks;

[MemoryDiagnoser]
[Config(typeof(BenchmarkConfig))]
public class BenchmarksStatusFilter
{
    [Params(1, 2, 3)]
    public int Status { get; set; }

    [Params(50, 200)]
    public int PageSize { get; set; }

    private DbContextOptions<BenchmarkDbContext> _options = null!;
    private DapperQueries _dapper = null!;

    [GlobalSetup]
    public void Setup()
    {
        var connectionString = BenchmarkEnvironment.GetConnectionStringOrThrow();
        _options = BenchmarkDbContext.CreateOptions(connectionString);
        _dapper = new DapperQueries(connectionString);
    }

    [Benchmark(Baseline = true)]
    public List<TransactionRecord> Dapper_FilterByStatus()
        => _dapper.FilterByStatus(Status, PageSize);

    [Benchmark]
    public List<TransactionRecord> EfCore_Tracking_FilterByStatus()
    {
        using var context = new BenchmarkDbContext(_options);
        var queries = new EfCoreQueries(context);
        return queries.FilterByStatusTracking(Status, PageSize);
    }

    [Benchmark]
    public List<TransactionRecord> EfCore_NoTracking_FilterByStatus()
    {
        using var context = new BenchmarkDbContext(_options);
        var queries = new EfCoreQueries(context);
        return queries.FilterByStatusNoTracking(Status, PageSize);
    }
}
