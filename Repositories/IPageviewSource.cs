using WikiTrends.Models;

namespace WikiTrends.Repositories;

public interface IPageviewSource
{
    IEnumerable<PageviewRecord> GetPageviews(DateTime date, IEnumerable<int> hours);
}