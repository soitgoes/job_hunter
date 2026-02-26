namespace JobHunter.Core.Models;

public class UserProfile
{
    public string? ResumePath { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Experience { get; set; } = string.Empty;
    public string Education { get; set; } = string.Empty;
    public List<string> MustHaves { get; set; } = new();
    public List<string> NiceToHaves { get; set; } = new();
}
