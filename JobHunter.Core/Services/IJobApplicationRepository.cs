using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public interface IJobApplicationRepository
{
    Task<IReadOnlyList<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<JobApplication?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<JobApplication?> GetByJobIdAndSourceAsync(string jobId, string source, CancellationToken cancellationToken = default);
    Task SaveAsync(JobApplication application, CancellationToken cancellationToken = default);
    Task AddCommunicationAsync(string applicationId, Communication communication, CancellationToken cancellationToken = default);
    Task SetOfferAsync(string applicationId, bool hasOffer, decimal? salary, CancellationToken cancellationToken = default);
}
