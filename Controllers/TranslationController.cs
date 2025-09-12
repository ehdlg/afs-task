using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using System;

[ApiController]
[Route("api/[controller]")]
public class TranslationController : ControllerBase
{
    private readonly ITranslatorService _translator;

    public TranslationController(ITranslatorService translator)
    {
        _translator = translator;
    }

    [HttpGet("leet")]
    public async Task<IActionResult> GetLeet([FromQuery] string text, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(text))
            return BadRequest(new { error = "Text is required" });

        try
        {
            var translated = await _translator.TranslateAsync(text, cancellationToken);
            await _translator.RecordTranslationAsync(text, translated, _translator.Name);
            return Ok(new
            {
                translator = _translator.Name,
                original = text,
                translated
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
