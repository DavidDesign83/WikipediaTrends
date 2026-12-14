namespace WikiTrends.Models;

public record PageviewRecord(
    string ArticleTitle,
    int Views,
    DateTime HourTimestamp);