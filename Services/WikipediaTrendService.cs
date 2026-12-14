using WikiTrends.Models;
using WikiTrends.Repositories;

namespace WikiTrends.Services;

public class WikipediaTrendService
{
    private static readonly string[] IgnoredPrefixes =
    [
        "Speciální:", "Wikipedie:", "Soubor:", "Kategorie:",
        "Šablona:", "Portál:", "Diskuse", "Wikipedista:", "Nápověda:", "MediaWiki:"
    ];

    private readonly IPageviewSource _source;

    public WikipediaTrendService(IPageviewSource source)
    {
        _source = source;
    }

    public List<PageviewRecord> GetTopArticles(
        DateTime date,
        int topCount,
        IEnumerable<int>? hours = null)
    {
        IEnumerable<int> targetHours = hours ?? Enumerable.Range(0, 24);

        return _source.GetPageviews(date, targetHours)
            .Where(record => IsRealArticle(record.ArticleTitle))
            .GroupBy(record => record.ArticleTitle)
            .Select(group => new PageviewRecord(
                group.Key,
                group.Sum(r => r.Views),
                date.Date))
            .OrderByDescending(record => record.Views)
            .Take(topCount)
            .ToList();
    }

    public List<ArticleTrend> GetBiggestMovers(
        DateTime yesterday,
        DateTime today,
        int topCount,
        IEnumerable<int>? hours = null)
    {
        IEnumerable<int> targetHours = hours ?? Enumerable.Range(0, 24);

        Dictionary<string, int> yesterdayViews = AggregateByArticle(yesterday, targetHours);
        Dictionary<string, int> todayViews = AggregateByArticle(today, targetHours);

        return todayViews
            .Select(entry => CreateTrend(entry.Key, yesterdayViews.GetValueOrDefault(entry.Key), entry.Value))
            .Where(trend => trend.Difference > 0)
            .OrderByDescending(trend => trend.Difference)
            .Take(topCount)
            .ToList();
    }

    public KeyValuePair<int, long> GetBusiestHour(
        DateTime date,
        IEnumerable<int>? hours = null)
    {
        IEnumerable<int> targetHours = hours ?? Enumerable.Range(0, 24);

        var hourlyTotals = _source.GetPageviews(date, targetHours)
            .GroupBy(record => record.HourTimestamp.Hour)
            .Select(group => new KeyValuePair<int, long>(
                group.Key,
                group.Sum(r => (long)r.Views)))
            .OrderByDescending(pair => pair.Value)
            .ToList();

        return hourlyTotals.Count > 0
            ? hourlyTotals[0]
            : new KeyValuePair<int, long>(-1, 0);
    }

    private Dictionary<string, int> AggregateByArticle(DateTime date, IEnumerable<int> hours)
    {
        return _source.GetPageviews(date, hours)
            .Where(record => IsRealArticle(record.ArticleTitle))
            .GroupBy(record => record.ArticleTitle)
            .ToDictionary(group => group.Key, group => group.Sum(r => r.Views));
    }

    private static ArticleTrend CreateTrend(string title, int yesterdayViews, int todayViews)
    {
        int difference = todayViews - yesterdayViews;
        double growthPercent = yesterdayViews > 0
            ? Math.Round((double)difference / yesterdayViews * 100.0, 1)
            : 100.0;

        return new ArticleTrend(title, yesterdayViews, todayViews, difference, growthPercent);
    }

    private static bool IsRealArticle(string title)
    {
        if (string.IsNullOrWhiteSpace(title) || title == "-" || title == "Hlavní strana")
        {
            return false;
        }

        return !IgnoredPrefixes.Any(prefix =>
            title.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }
}