using Microsoft.EntityFrameworkCore;

namespace DataAccess.Benchmarks;

internal sealed class BenchmarkDbContext : DbContext
{
    public BenchmarkDbContext(DbContextOptions<BenchmarkDbContext> options)
        : base(options)
    {
    }

    public DbSet<TransactionRecord> Transactions => Set<TransactionRecord>();

    public static DbContextOptions<BenchmarkDbContext> CreateOptions(string connectionString)
    {
        var builder = new DbContextOptionsBuilder<BenchmarkDbContext>();
        builder.UseNpgsql(connectionString);
        return builder.Options;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TransactionRecord>();
        entity.ToTable("transactions");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Id).HasColumnName("id");
        entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
        entity.Property(x => x.Amount).HasColumnName("amount").HasColumnType("numeric(12,2)");
        entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone");
        entity.Property(x => x.Status).HasColumnName("status").IsRequired();

        entity.HasIndex(x => new { x.Status, x.Id });
        entity.HasIndex(x => x.CreatedAt);
    }
}
