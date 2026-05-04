namespace NPS.Domain.Entities;

public sealed class Vote
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public byte Score { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
