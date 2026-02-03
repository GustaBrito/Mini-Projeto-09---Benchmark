using Microsoft.EntityFrameworkCore;

namespace DataAccess.Benchmarks;

internal static class DbSeeder
{
    public static void Seed(string connectionString, int totalRecords, bool reset)
    {
        if (totalRecords <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalRecords), "Total de registros deve ser maior que zero.");
        }

        var options = BenchmarkDbContext.CreateOptions(connectionString);
        using var context = new BenchmarkDbContext(options);
        context.Database.EnsureCreated();
        EnsureIndexes(context);

        if (reset)
        {
            context.Database.ExecuteSqlRaw("TRUNCATE TABLE transactions RESTART IDENTITY");
        }

        var existing = context.Transactions.Count();
        if (existing >= totalRecords)
        {
            return;
        }

        var random = new Random(12345 + existing);
        var needed = totalRecords - existing;
        var batchSize = 2000;
        var buffer = new List<TransactionRecord>(batchSize);

        context.ChangeTracker.AutoDetectChangesEnabled = false;

        for (var i = 0; i < needed; i++)
        {
            var index = existing + i + 1;
            buffer.Add(new TransactionRecord
            {
                Name = $"Cliente {index:000000}",
                Amount = Math.Round((decimal)random.NextDouble() * 1000m + 1m, 2),
                CreatedAt = DateTime.UtcNow.AddMinutes(-random.Next(0, 60 * 24 * 90)),
                Status = random.Next(1, 5)
            });

            if (buffer.Count >= batchSize)
            {
                context.Transactions.AddRange(buffer);
                context.SaveChanges();
                buffer.Clear();
            }
        }

        if (buffer.Count > 0)
        {
            context.Transactions.AddRange(buffer);
            context.SaveChanges();
        }

        context.ChangeTracker.AutoDetectChangesEnabled = true;
    }

    private static void EnsureIndexes(BenchmarkDbContext context)
    {
        context.Database.ExecuteSqlRaw("""
create index if not exists ix_transactions_status_id
    on transactions (status, id);
""");
    }
}
