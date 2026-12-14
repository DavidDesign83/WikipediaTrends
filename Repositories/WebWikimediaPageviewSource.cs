namespace WikiTrends.Repositories;

public class WebWikimediaPageviewSource : GzipPageviewSourceBase
{
    private readonly HttpClient _httpClient;
    private readonly string _cacheDirectory;

    public WebWikimediaPageviewSource(HttpClient httpClient, string cacheDirectory)
    {
        _httpClient = httpClient;
        _cacheDirectory = cacheDirectory;
        Directory.CreateDirectory(_cacheDirectory);
    }

    protected override Stream? OpenHourStream(DateTime date, int hour)
    {
        string fileName = $"pageviews-{date:yyyyMMdd}-{hour:D2}0000.gz";
        string cachedPath = Path.Combine(_cacheDirectory, fileName);

        if (!File.Exists(cachedPath))
        {
            string url = $"https://dumps.wikimedia.org/other/pageviews/{date:yyyy}/{date:yyyy-MM}/{fileName}";
            using HttpResponseMessage response = _httpClient
                .GetAsync(url, HttpCompletionOption.ResponseHeadersRead)
                .GetAwaiter()
                .GetResult();

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            string tempPath = cachedPath + ".tmp";
            using (Stream remoteStream = response.Content.ReadAsStream())
            using (FileStream fileStream = File.Create(tempPath))
            {
                remoteStream.CopyTo(fileStream);
            }

            File.Move(tempPath, cachedPath, overwrite: true);
        }

        return File.OpenRead(cachedPath);
    }
}