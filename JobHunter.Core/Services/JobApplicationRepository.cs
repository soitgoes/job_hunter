using System.Text.Json;
using JobHunter.Core.Models;

namespace JobHunter.Core.Services;

public class JobApplicationRepository : IJobApplicationRepository
{
    private readonly IAppDataPath _appDataPath;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JobApplicationRepository(IAppDataPath appDataPath)
    {
        _appDataPath = appDataPath;
    }

    private string ApplicationsPath => Path.Combine(_appDataPath.Root, "applications.json");

    public async Task<IReadOnlyList<JobApplication>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var path = ApplicationsPath;
        if (!File.Exists(path))
            return Array.Empty<JobApplication>();
        var json = await File.ReadAllTextAsync(path, cancellationToken);
        var list = JsonSerializer.Deserialize<List<JobApplication>>(json);
        return list ?? new List<JobApplication>();
    }

    public async Task<JobApplication?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);
        return all.FirstOrDefault(a => a.Id == id);
    }

    public async Task<JobApplication?> GetByJobIdAndSourceAsync(string jobId, string source, CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);
        return all.FirstOrDefault(a => a.JobId == jobId && a.Source == source);
    }

    public async Task SaveAsync(JobApplication application, CancellationToken cancellationToken = default)
    {
        var list = (await GetAllAsync(cancellationToken)).ToList();
        var idx = list.FindIndex(a => a.Id == application.Id);
        if (idx >= 0)
            list[idx] = application;
        else
            list.Add(application);
        await WriteAllAsync(list, cancellationToken);
    }

    public async Task AddCommunicationAsync(string applicationId, Communication communication, CancellationToken cancellationToken = default)
    {
        var app = await GetByIdAsync(applicationId, cancellationToken);
        if (app == null) return;
        app.Communications ??= new List<Communication>();
        app.Communications.Add(communication);
        await SaveAsync(app, cancellationToken);
    }

    public async Task SetOfferAsync(string applicationId, bool hasOffer, decimal? salary, CancellationToken cancellationToken = default)
    {
        var app = await GetByIdAsync(applicationId, cancellationToken);
        if (app == null) return;
        app.HasOffer = hasOffer;
        app.OfferSalary = salary;
        await SaveAsync(app, cancellationToken);
    }

    private async Task WriteAllAsync(List<JobApplication> list, CancellationToken cancellationToken)
    {
        var dir = Path.GetDirectoryName(ApplicationsPath)!;
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        var json = JsonSerializer.Serialize(list, Options);
        await File.WriteAllTextAsync(ApplicationsPath, json, cancellationToken);
    }
}
