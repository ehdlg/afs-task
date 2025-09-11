using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace afs.Services;

public class LeetTranslatorService : ITranslatorService
{
    private readonly HttpClient _httpClient;

    public LeetTranslatorService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public string Name => "Leet";

    public async Task<string> TranslateAsync(string text, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync(
            $"leetspeak.json?text={System.Net.WebUtility.UrlEncode(text)}",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        using var doc = JsonDocument.Parse(json);
        var translated = doc.RootElement
            .GetProperty("contents")
            .GetProperty("translated")
            .GetString();

        return translated ?? string.Empty;
    }
}
