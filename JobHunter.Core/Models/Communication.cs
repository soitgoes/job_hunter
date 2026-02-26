namespace JobHunter.Core.Models;

public class Communication
{
    public string Id { get; set; } = string.Empty;
    public string JobApplicationId { get; set; } = string.Empty;
    public CommunicationDirection Direction { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; }
}
