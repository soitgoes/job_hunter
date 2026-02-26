namespace JobHunter.Core.Models;

public class JobApplication
{
    public string Id { get; set; } = string.Empty;
    public string JobId { get; set; } = string.Empty;
    public string JobUrl { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public DateTime? AppliedToDateTime { get; set; }
    private List<Communication>? _communications;

    public List<Communication> Communications
    {
        get => _communications ??= new List<Communication>();
        set => _communications = value;
    }
    public bool HasOffer { get; set; }
    public decimal? OfferSalary { get; set; }
}
