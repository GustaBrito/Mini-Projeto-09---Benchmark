using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Benchmarks;

[MemoryDiagnoser]
[Config(typeof(BenchmarkConfig))]
public class BenchmarksById
{
    private DbContextOptions<BenchmarkDbContext> _options = null!;
    private DapperQueries _dapper = null!;
    private int _targetId;

    [GlobalSetup]
    public void Setup()
    {
        var connectionString = BenchmarkEnvironment.GetConnectionStringOrThrow();
        _options = BenchmarkDbContext.CreateOptions(connectionString);
        _dapper = new DapperQueries(connectionString);
        _targetId = BenchmarkData.GetRepresentativeId(connectionString);
    }

    [Benchmark(Baseline = true)]
    public TransactionRecord? Dapper_ById()
        => _dapper.GetById(_targetId);

    [Benchmark]
    public TransactionRecord? EfCore_Tracking_ById()
    {
        using var context = new BenchmarkDbContext(_options);
        var queries = new EfCoreQueries(context);
        return queries.GetByIdTracking(_targetId);
    }

    [Benchmark]
    public TransactionRecord? EfCore_NoTracking_ById()
    {
        using var context = new BenchmarkDbContext(_options);
        var queries = new EfCoreQueries(context);
        return queries.GetByIdNoTracking(_targetId);
    }
}
