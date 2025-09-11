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
    /// Name of the translator (e.g., "Leet", "Yoda").
    /// </summary>
    string Name { get; }
}
