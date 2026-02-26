using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public class CommunicationManager : ICommunicationManager
{
    private readonly IJobApplicationRepository _applicationRepository;

    public CommunicationManager(IJobApplicationRepository applicationRepository)
    {
        _applicationRepository = applicationRepository;
    }

    public async Task<IReadOnlyList<JobApplication>> GetApplicationsByMostActivityAsync(CancellationToken cancellationToken = default)
    {
        var all = await _applicationRepository.GetAllAsync(cancellationToken);
        return all
            .OrderByDescending(a => GetMostRecentActivity(a))
            .ToList();
    }

    public async Task RecordOutreachAsync(string applicationId, CommunicationDirection direction, string note, CancellationToken cancellationToken = default)
    {
        var communication = new Communication
        {
            Id = Guid.NewGuid().ToString(),
            JobApplicationId = applicationId,
            Direction = direction,
            Note = note,
            RecordedAt = DateTime.UtcNow
        };
        await _applicationRepository.AddCommunicationAsync(applicationId, communication, cancellationToken);
    }

    public async Task FlagOfferAsync(string applicationId, decimal? salary, CancellationToken cancellationToken = default)
    {
        await _applicationRepository.SetOfferAsync(applicationId, true, salary, cancellationToken);
    }

    public async Task UnflagOfferAsync(string applicationId, CancellationToken cancellationToken = default)
    {
        await _applicationRepository.SetOfferAsync(applicationId, false, null, cancellationToken);
    }

    private static DateTime GetMostRecentActivity(JobApplication a)
    {
        var commMax = a.Communications?.Count > 0
            ? a.Communications!.Max(c => c.RecordedAt)
            : DateTime.MinValue;
        var apply = a.AppliedToDateTime ?? DateTime.MinValue;
        return commMax > apply ? commMax : apply;
    }
}
