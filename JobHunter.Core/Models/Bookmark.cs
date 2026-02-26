namespace JobHunter.Core.Models;

public class Bookmark
{
    public string Id { get; set; } = string.Empty;
    public string JobId { get; set; } = string.Empty;
    public string JobUrl { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public DateTime SavedAt { get; set; }
}
