using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using afs.Models;

namespace afs.Services;

public class RateLimitExceededException : Exception
{
    public RateLimitExceededException(string message) : base(message) { }
}

public class LeetTranslatorService : ITranslatorService
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _db;

    public LeetTranslatorService(HttpClient httpClient, AppDbContext db)
    {
        _httpClient = httpClient;
        _db = db;
    }

    public string Name => "Leet";

    public async Task<string> TranslateAsync(string text, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync(
            $"leetspeak.json?text={System.Net.WebUtility.UrlEncode(text)}",
            cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
        {
            throw new RateLimitExceededException("API rate limit exceeded. Please try again later.");
        }

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        using var doc = JsonDocument.Parse(json);
        var translated = doc.RootElement
            .GetProperty("contents")
            .GetProperty("translated")
            .GetString();

        return translated ?? string.Empty;
    }

    public async Task RecordTranslationAsync(string originalText, string translatedText, string translator)
    {
        var record = new TranslationRecord
        {
            OriginalText = originalText,
            TranslatedText = translatedText,
            Translator = translator
        };
        _db.TranslationRecords.Add(record);
        await _db.SaveChangesAsync();
    }
}
