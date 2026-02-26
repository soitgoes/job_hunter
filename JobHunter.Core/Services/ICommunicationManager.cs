using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public interface ICommunicationManager
{
    Task<IReadOnlyList<JobApplication>> GetApplicationsByMostActivityAsync(CancellationToken cancellationToken = default);
    Task RecordOutreachAsync(string applicationId, CommunicationDirection direction, string note, CancellationToken cancellationToken = default);
    Task FlagOfferAsync(string applicationId, decimal? salary, CancellationToken cancellationToken = default);
    Task UnflagOfferAsync(string applicationId, CancellationToken cancellationToken = default);
}
