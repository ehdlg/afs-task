using System.Threading;
using System.Threading.Tasks;

public interface ITranslatorService
{
    /// <summary>
    /// Translates the given text asynchronously.
    /// </summary>
    /// <param name="text">The text to translate.</param>
    /// <param name="cancellationToken">Optional token to cancel the operation.</param>
    /// <returns>The translated text.</returns>
    Task<string> TranslateAsync(string text, CancellationToken cancellationToken = default);

    /// <summary>
    /// Records a translation with all details.
    /// </summary>
    /// <param name="originalText">The original text.</param>
    /// <param name="translatedText">The translated text.</param>
    /// <param name="translator">The translator name.</param>
    /// <returns>A Task representing the async operation.</returns>
    Task RecordTranslationAsync(string originalText, string translatedText, string translator);

    /// <summary>
    /// Name of the translator (e.g., "Leet", "Yoda").
    /// </summary>
    string Name { get; }
}
