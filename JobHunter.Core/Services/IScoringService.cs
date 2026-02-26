using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public interface IScoringService
{
    int Score(Job job, UserProfile? profile);
}
