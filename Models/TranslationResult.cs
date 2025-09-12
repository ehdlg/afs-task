namespace afs.Models;

public class TranslationResult
{
    public bool Success { get; set; }
    public string OriginalText { get; set; } = string.Empty;
    public string TranslatedText { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string RawResponse { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
}
