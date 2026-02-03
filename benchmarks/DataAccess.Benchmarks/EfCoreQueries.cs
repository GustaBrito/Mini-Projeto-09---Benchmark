using Microsoft.EntityFrameworkCore;

namespace DataAccess.Benchmarks;

internal sealed class EfCoreQueries
{
    private readonly BenchmarkDbContext _context;

    public EfCoreQueries(BenchmarkDbContext context)
    {
        _context = context;
    }

    public TransactionRecord? GetByIdTracking(int id)
        => _context.Transactions.FirstOrDefault(x => x.Id == id);

    public TransactionRecord? GetByIdNoTracking(int id)
        => _context.Transactions.AsNoTracking().FirstOrDefault(x => x.Id == id);

    public List<TransactionRecord> GetPagedTracking(int pageNumber, int pageSize)
        => _context.Transactions
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

    public List<TransactionRecord> GetPagedNoTracking(int pageNumber, int pageSize)
        => _context.Transactions
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

    public List<TransactionRecord> FilterByStatusTracking(int status, int pageSize)
        => _context.Transactions
            .Where(x => x.Status == status)
            .OrderBy(x => x.Id)
            .Take(pageSize)
            .ToList();

    public List<TransactionRecord> FilterByStatusNoTracking(int status, int pageSize)
        => _context.Transactions
            .AsNoTracking()
            .Where(x => x.Status == status)
            .OrderBy(x => x.Id)
            .Take(pageSize)
            .ToList();
}
