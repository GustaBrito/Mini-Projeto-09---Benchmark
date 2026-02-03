namespace DataAccess.Benchmarks;

public sealed class TransactionRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Status { get; set; }
}
