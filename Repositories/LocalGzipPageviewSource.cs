namespace WikiTrends.Repositories;

public class LocalGzipPageviewSource : GzipPageviewSourceBase
{
    private readonly string _dataDirectory;

    public LocalGzipPageviewSource(string dataDirectory)
    {
        _dataDirectory = dataDirectory;
    }

    protected override Stream? OpenHourStream(DateTime date, int hour)
    {
        string fileName = $"pageviews-{date:yyyyMMdd}-{hour:D2}0000.gz";
        string fullPath = Path.Combine(_dataDirectory, fileName);

        return File.Exists(fullPath) ? File.OpenRead(fullPath) : null;
    }
}