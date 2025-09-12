using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using System;
using afs.Models;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class TranslationController : ControllerBase
{
    private readonly ITranslatorService _translator;
    private readonly ITranslationRecordService _recordService;

    public TranslationController(ITranslatorService translator, ITranslationRecordService recordService)
    {
        _translator = translator;
        _recordService = recordService;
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

    [HttpGet("records")]
    public async Task<IActionResult> GetRecords(
        [FromQuery] string? search = null,
        [FromQuery] string? translator = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var records = await _recordService.GetRecordsAsync(search, translator, fromDate, toDate);
        return Ok(records);
    }
}
