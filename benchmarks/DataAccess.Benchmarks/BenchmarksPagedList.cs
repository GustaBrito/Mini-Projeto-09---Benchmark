using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Benchmarks;

[MemoryDiagnoser]
[Config(typeof(BenchmarkConfig))]
public class BenchmarksPagedList
{
    [Params(25, 50, 100)]
    public int PageSize { get; set; }

    [Params(1, 5, 10)]
    public int PageNumber { get; set; }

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
    public List<TransactionRecord> Dapper_PagedList()
        => _dapper.GetPaged(PageNumber, PageSize);

    [Benchmark]
    public List<TransactionRecord> EfCore_Tracking_PagedList()
    {
        using var context = new BenchmarkDbContext(_options);
        var queries = new EfCoreQueries(context);
        return queries.GetPagedTracking(PageNumber, PageSize);
    }

    [Benchmark]
    public List<TransactionRecord> EfCore_NoTracking_PagedList()
    {
        using var context = new BenchmarkDbContext(_options);
        var queries = new EfCoreQueries(context);
        return queries.GetPagedNoTracking(PageNumber, PageSize);
    }
}
