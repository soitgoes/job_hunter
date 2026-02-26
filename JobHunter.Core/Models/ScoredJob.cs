namespace JobHunter.Core.Models;

public class ScoredJob
{
    public Job Job { get; set; } = null!;
    public int Score { get; set; }
}
