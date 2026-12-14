# WikiTrends – Trendy na české Wikipedii



Konzolová aplikace v C# (.NET 10), která pomocí proudového čtení komprimovaných souborů `.gz` (`GZipStream`, `StreamReader`) a dotazů LINQ analyzuje hodinovou návštěvnost článků na české Wikipedii (`cs`).



## Otázky, na které aplikace odpovídá



**Které články byly na české Wikipedii v daném dni a časovém rozsahu nejčtenější?** (vynechává hlavní stranu a servisní/diskusní stránky typu `Speciální:` nebo `Soubor:`)
**Které články jsou největší „skokani“ oproti předchozímu dni?** (největší absolutní nárůst zobrazení spolu s procentuálním růstem)
**Která hodina dne byla na české Wikipedii nejrušnější?**


## Zdroj dat a jejich umístění



Data pocházejí z veřejných archivů nadace Wikimedia:

**Zdroj:** [https://dumps.wikimedia.org/other/pageviews/](https://dumps.wikimedia.org/other/pageviews/)
**Formát souborů:** `pageviews-RRRRMMDD-HH0000.gz` (např. `pageviews-20261201-180000.gz`)


Aplikace podporuje dva režimy práce s daty:

**Automatické stažení z webu (doporučeno):** Při volbě `1` po spuštění aplikace sama stáhne potřebné hodinové soubory přes `HttpClient` a uloží je do lokální složky `data/` (v aktuálním pracovním adresáři) jako cache pro další spuštění.
**Pouze lokální soubory:** Stáhněte vybrané hodinové soubory `.gz` z odkazu výše, vložte je do složky `data/` v kořenovém adresáři projektu a po spuštění zvolte možnost `2`.


## Jak aplikaci spustit



Požadavky: nainstalované **.NET 10 SDK**.



```bash
git clone [https://github.com/DavidDesign83/WikipediaTrends.git](https://github.com/DavidDesign83/WikipediaTrends.git)
cd WikipediaTrends
dotnet run

```



Po spuštění vyberte zdroj dat (`1` = Web Wikimedia s lokální cache, `2` = pouze lokální `.gz` soubory). Výchozí analyzovaný rozsah je `18:00–20:00 UTC` (lze jej kdykoli změnit volbou `4` v menu, aby se zbytečně nestahovaly všechny hodiny celého dne).



## Architektura



Projekt je rozdělen do čtyř oblastí (složky = namespaces) se závislostmi vedenými jedním směrem (`UI → Services → Repositories → Models`):

`WikiTrends.Models` – datové záznamy `PageviewRecord` a `ArticleTrend`.
`WikiTrends.Repositories` – rozhraní `IPageviewSource`, abstraktní základ `GzipPageviewSourceBase` pro proudové čtení a dvě implementace (`LocalGzipPageviewSource`, `WebWikimediaPageviewSource`).
`WikiTrends.Services` – třída `WikipediaTrendService` s LINQ agregacemi a výpočty statistik.
`WikiTrends.UI` – třída `ConsoleUi` zajišťující konzolové menu a formátovaný výpis.
`Program.cs` – stojí mimo oblasti, vytváří instance a propojuje je.


Aktuální diagram tříd, zdůvodnění návrhu a popis změn oproti původnímu plánu jsou přiloženy v dokumentaci projektu.



## AI Prompts



### Prompt 1 – Vrstva Repositories (proudové čtení `.gz` a dva zdroje dat)

> **Kontext:** Konzolová aplikace v C# (.NET 10) analyzující hodinové soubory pageviews z Wikimedia (`pageviews-RRRRMMDD-HH0000.gz`, řádky ve formátu `cs Nazev_clanku 1234 0`). V `WikiTrends.Models` mám `record PageviewRecord(string ArticleTitle, int Views, DateTime HourTimestamp)`.

> **Úkol:** Napiš rozhraní `IPageviewSource`, abstraktní bázovou třídu `GzipPageviewSourceBase` pro proudové čtení přes `GZipStream` a `StreamReader` (pouze prefix `cs `, parsování přes `CultureInfo.InvariantCulture`) a dvě implementace: `LocalGzipPageviewSource` a `WebWikimediaPageviewSource` s ukládáním stažených souborů do cache.

> **Pravidla:** C#, .NET 10, jedna třída/rozhraní na soubor, namespace `WikiTrends.Repositories`, žádné `File.ReadAllLines`, žádné výpisy do konzole.

> **Výstup:** Kód jednotlivých souborů.



*Použití a úpravy:* Použil jsem navržené rozhraní i abstraktní třídu s proudovým čtením přes `yield return`, doplnil jsem pouze bezpečné atomické uložení staženého souboru přes `.tmp` a kontrolu platného rozsahu hodin `0–23`.



### Prompt 2 – Vrstva Services (LINQ statistiky a porovnání dnů)

> **Kontext:** Aplikace `WikiTrends` v C# (.NET 10), mám `IPageviewSource` s metodou `GetPageviews(DateTime date, IEnumerable<int> hours)` a modely `PageviewRecord` a `ArticleTrend`.

> **Úkol:** Napiš třídu `WikipediaTrendService`, která dostane `IPageviewSource` přes konstruktor a pomocí LINQ implementuje metody `GetTopArticles`, `GetBiggestMovers` (porovnání dvou dnů) a `GetBusiestHour`.

> **Pravidla:** Jedna třída na soubor, namespace `WikiTrends.Services`, čisté LINQ bez přístupu k souborům a konzoli, vyfiltrovat servisní stránky Wikipedie (`Speciální:`, `Soubor:`, `Hlavní strana` apod.).

> **Výstup:** Kód třídy `WikipediaTrendService`.



*Použití a úpravy:* Převzal jsem LINQ agregace a filtrování servisních prefixů, upravil jsem signatury metod přidáním volitelného parametru `hours` pro možnost analyzovat jen vybraný úsek dne.



### Prompt 3 – Vrstva UI a propojení v Program.cs

> **Kontext:** Aplikace `WikiTrends` v C# (.NET 10), hotové vrstvy `Models`, `Repositories` a `Services` (`WikipediaTrendService`).

> **Úkol:** Napiš třídu `ConsoleUi` s jednoduchým číselným menu pro vypsání top článků, skokanů dne, nejrušnější hodiny a změnu rozsahu hodin, a napiš `Program.cs`, který umožní výběr mezi `WebWikimediaPageviewSource` a `LocalGzipPageviewSource` a propojí vrstvy.

> **Pravidla:** Jedna třída na soubor, `ConsoleUi` v namespace `WikiTrends.UI` nesmí obsahovat LINQ ani číst soubory, `Program.cs` s klasickou metodou `Main`.

> **Výstup:** Kód souborů `ConsoleUi.cs` a `Program.cs`.



*Použití a úpravy:* Použil jsem strukturu menu i tabulkový výpis v konzoli, navíc jsem v `Program.cs` nastavil `Console.OutputEncoding = Encoding.UTF8` pro správnou českou diakritiku a hlavičku `User-Agent` vyžadovanou serverem Wikimedia.