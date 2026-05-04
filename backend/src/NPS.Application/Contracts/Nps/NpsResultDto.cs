namespace NPS.Application.Contracts.Nps;

public sealed record NpsResultDto
{
    public int TotalEncuestados { get; init; }
    public int Promotores { get; init; }
    public int Neutros { get; init; }
    public int Detractores { get; init; }
    public decimal Nps { get; init; }
}
