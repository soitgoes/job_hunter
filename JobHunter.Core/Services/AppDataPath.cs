namespace JobHunter.Core.Services;

public class AppDataPath : IAppDataPath
{
    public string Root =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "JobHunter");
}
