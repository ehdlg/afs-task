namespace afs.Models;

public class TranslationResult
{
    public bool Success { get; set; }
    public string OriginalText { get; set; }
    public string TranslatedText { get; set; }
    public int StatusCode { get; set; }
    public string RawResponse { get; set; }
    public string ErrorMessage { get; set; }
}
