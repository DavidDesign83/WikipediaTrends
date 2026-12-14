using System.Globalization;
using System.IO.Compression;
using WikiTrends.Models;

namespace WikiTrends.Repositories;

public abstract class GzipPageviewSourceBase : IPageviewSource
{
    public IEnumerable<PageviewRecord> GetPageviews(DateTime date, IEnumerable<int> hours)
    {
        foreach (int hour in hours)
        {
            if (hour is < 0 or > 23)
            {
                continue;
            }

            using Stream? stream = OpenHourStream(date, hour);
            if (stream is null)
            {
                continue;
            }

            var timestamp = new DateTime(date.Year, date.Month, date.Day, hour, 0, 0, DateTimeKind.Utc);
            foreach (PageviewRecord record in ParseStream(stream, timestamp))
            {
                yield return record;
            }
        }
    }

    protected abstract Stream? OpenHourStream(DateTime date, int hour);

    protected IEnumerable<PageviewRecord> ParseStream(Stream stream, DateTime timestamp)
    {
        using var gzipStream = new GZipStream(stream, CompressionMode.Decompress);
        using var reader = new StreamReader(gzipStream);

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (!line.StartsWith("cs ", StringComparison.Ordinal))
            {
                continue;
            }

            string[] parts = line.Split(' ');
            if (parts.Length < 3)
            {
                continue;
            }

            if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int views))
            {
                continue;
            }

            string title = parts[1].Replace('_', ' ');
            yield return new PageviewRecord(title, views, timestamp);
        }
    }
}