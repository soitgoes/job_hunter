using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public class ScoringService : IScoringService
{
    private const int MustHavePoints = 10;
    private const int NiceToHavePoints = 3;

    public int Score(Job job, UserProfile? profile)
    {
        if (profile == null || (profile.MustHaves.Count == 0 && profile.NiceToHaves.Count == 0))
            return 0;

        var jobFeatures = job.Features?.Select(f => f.Trim()).Where(f => !string.IsNullOrEmpty(f)).ToList() ?? new List<string>();
        var mustHaves = profile.MustHaves.Select(m => m.Trim()).Where(m => !string.IsNullOrEmpty(m)).ToList();
        var niceToHaves = profile.NiceToHaves.Select(n => n.Trim()).Where(n => !string.IsNullOrEmpty(n)).ToList();

        var score = 0;

        foreach (var must in mustHaves)
        {
            if (jobFeatures.Any(f => f.Contains(must, StringComparison.OrdinalIgnoreCase)))
                score += MustHavePoints;
            else
                return 0;
        }

        foreach (var nice in niceToHaves)
        {
            if (jobFeatures.Any(f => f.Contains(nice, StringComparison.OrdinalIgnoreCase)))
                score += NiceToHavePoints;
        }

        return score;
    }
}
