using System.Text;
using WikiTrends.Repositories;
using WikiTrends.Services;
using WikiTrends.UI;

namespace WikiTrends;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        string dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDirectory);

        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("WikiTrendsVOB/1.0 (VUT Brno student project)");

        Console.WriteLine($"Složka pro data: {dataDirectory}");
        Console.WriteLine("Vyberte zdroj dat:");
        Console.WriteLine("1 - Web Wikimedia (automaticky stáhne potřebné hodiny a uloží je do složky data)");
        Console.WriteLine("2 - Pouze lokální soubory .gz ze složky data");
        Console.Write("Volba (Enter = 1): ");

        string? mode = Console.ReadLine()?.Trim();

        IPageviewSource source = mode == "2"
            ? new LocalGzipPageviewSource(dataDirectory)
            : new WebWikimediaPageviewSource(httpClient, dataDirectory);

        var service = new WikipediaTrendService(source);
        var ui = new ConsoleUi(service);
        ui.Run();
    }
}