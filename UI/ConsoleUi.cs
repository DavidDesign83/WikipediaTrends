using System.Globalization;
using WikiTrends.Models;
using WikiTrends.Services;

namespace WikiTrends.UI;

public class ConsoleUi
{
    private readonly WikipediaTrendService _service;
    private int _startHour = 18;
    private int _endHour = 20;

    public ConsoleUi(WikipediaTrendService service)
    {
        _service = service;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            PrintMenu();
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ShowTopArticles();
                        break;
                    case "2":
                        ShowBiggestMovers();
                        break;
                    case "3":
                        ShowBusiestHour();
                        break;
                    case "4":
                        ChangeHourRange();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Neplatná volba, zkuste to znovu.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Chyba při zpracování dat: {ex.Message}");
            }
        }
    }

    private void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== Trendy na české Wikipedii ===");
        Console.WriteLine($"Analyzované hodiny (UTC): {_startHour:D2}:00 - {_endHour:D2}:00");
        Console.WriteLine("1 - Nejčtenější články dne");
        Console.WriteLine("2 - Největší skokani oproti předchozímu dni");
        Console.WriteLine("3 - Nejrušnější hodina dne");
        Console.WriteLine("4 - Změnit rozsah hodin");
        Console.WriteLine("0 - Konec");
        Console.Write("Vyberte možnost: ");
    }

    private void ShowTopArticles()
    {
        DateTime date = ReadDate("Zadejte datum", DateTime.UtcNow.Date.AddDays(-2));
        int count = ReadInt("Počet článků", 10, 1, 50);

        Console.WriteLine("Načítám a zpracovávám data...");
        List<PageviewRecord> topArticles = _service.GetTopArticles(date, count, GetSelectedHours());

        if (topArticles.Count == 0)
        {
            Console.WriteLine("Pro zadané datum a hodiny nebyla nalezena žádná data.");
            return;
        }

        Console.WriteLine($"\nTop {topArticles.Count} článků ({date:yyyy-MM-dd}, {_startHour:D2}-{_endHour:D2} UTC):");
        Console.WriteLine($"{"#",-4} {"Článek",-48} {"Zobrazení",10}");
        Console.WriteLine(new string('-', 64));

        for (int i = 0; i < topArticles.Count; i++)
        {
            PageviewRecord item = topArticles[i];
            Console.WriteLine($"{i + 1,-4} {Truncate(item.ArticleTitle, 46),-48} {item.Views,10:N0}");
        }
    }

    private void ShowBiggestMovers()
    {
        DateTime today = ReadDate("Zadejte cílové datum", DateTime.UtcNow.Date.AddDays(-2));
        DateTime yesterday = today.AddDays(-1);
        int count = ReadInt("Počet skokanů", 10, 1, 50);

        Console.WriteLine($"Porovnávám {yesterday:yyyy-MM-dd} a {today:yyyy-MM-dd}...");
        List<ArticleTrend> movers = _service.GetBiggestMovers(yesterday, today, count, GetSelectedHours());

        if (movers.Count == 0)
        {
            Console.WriteLine("Nepodařilo se najít dostatek dat pro porovnání obou dnů.");
            return;
        }

        Console.WriteLine($"\nNejvětší skokani ({yesterday:yyyy-MM-dd} -> {today:yyyy-MM-dd}):");
        Console.WriteLine($"{"#",-4} {"Článek",-36} {"Včera",9} {"Dnes",9} {"Rozdíl",9} {"Růst",9}");
        Console.WriteLine(new string('-', 80));

        for (int i = 0; i < movers.Count; i++)
        {
            ArticleTrend item = movers[i];
            string growth = $"+{item.GrowthPercent.ToString("F1", CultureInfo.InvariantCulture)} %";
            Console.WriteLine(
                $"{i + 1,-4} {Truncate(item.ArticleTitle, 34),-36} {item.YesterdayViews,9:N0} {item.TodayViews,9:N0} {item.Difference,9:+#,##0;-#,##0;0} {growth,9}");
        }
    }

    private void ShowBusiestHour()
    {
        DateTime date = ReadDate("Zadejte datum", DateTime.UtcNow.Date.AddDays(-2));

        Console.WriteLine("Analyzuji hodinovou návštěvnost...");
        KeyValuePair<int, long> busiest = _service.GetBusiestHour(date, GetSelectedHours());

        if (busiest.Key < 0)
        {
            Console.WriteLine("Pro zadané datum nebyla nalezena žádná data.");
            return;
        }

        Console.WriteLine(
            $"\nNejrušnější hodina dne {date:yyyy-MM-dd} (v rozsahu {_startHour:D2}-{_endHour:D2} UTC): " +
            $"{busiest.Key:D2}:00 UTC ({busiest.Value:N0} zobrazení).");
    }

    private void ChangeHourRange()
    {
        int start = ReadInt("Počáteční hodina UTC (0-23)", _startHour, 0, 23);
        int end = ReadInt("Koncová hodina UTC (0-23)", _endHour, start, 23);

        _startHour = start;
        _endHour = end;
        Console.WriteLine($"Rozsah hodin nastaven na {_startHour:D2}:00 - {_endHour:D2}:00 UTC.");
    }

    private IEnumerable<int> GetSelectedHours() =>
        Enumerable.Range(_startHour, _endHour - _startHour + 1);

    private static DateTime ReadDate(string prompt, DateTime defaultValue)
    {
        Console.Write($"{prompt} (RRRR-MM-DD, Enter = {defaultValue:yyyy-MM-dd}): ");
        string? input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
        {
            return defaultValue;
        }

        if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
        {
            return parsed;
        }

        Console.WriteLine($"Neplatný formát, použiji výchozí datum {defaultValue:yyyy-MM-dd}.");
        return defaultValue;
    }

    private static int ReadInt(string prompt, int defaultValue, int min, int max)
    {
        Console.Write($"{prompt} ({min}-{max}, Enter = {defaultValue}): ");
        string? input = Console.ReadLine()?.Trim();

        if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
            && value >= min && value <= max)
        {
            return value;
        }

        return defaultValue;
    }

    private static string Truncate(string text, int maxLength) =>
        text.Length <= maxLength ? text : text[..(maxLength - 3)] + "...";
}