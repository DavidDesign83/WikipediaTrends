namespace WikiTrends.Models;

public record ArticleTrend(
    string ArticleTitle,
    int YesterdayViews,
    int TodayViews,
    int Difference,
    double GrowthPercent);