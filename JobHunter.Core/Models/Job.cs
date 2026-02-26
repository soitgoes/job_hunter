namespace JobHunter.Core.Models;

public class Job
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IReadOnlyList<string> Features { get; set; } = Array.Empty<string>();
    public string Url { get; set; } = string.Empty;
    public DateTime? AppliedToDateTime { get; set; }
    public string Source { get; set; } = string.Empty;
}
