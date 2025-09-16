using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace afs.Tests.Unit;

public class TranslationControllerTests
{
    private class FakeTranslator : ITranslatorService
    {
        public string Name => "Leet";
        public Task<string> TranslateAsync(string text, CancellationToken cancellationToken = default) => Task.FromResult($"T:{text}");
        public Task RecordTranslationAsync(string originalText, string translatedText, string translator) => Task.CompletedTask;
    }

    private class FakeRecordService : ITranslationRecordService
    {
        public Task<System.Collections.Generic.List<afs.Models.TranslationRecord>> GetRecordsAsync(string? search = null, string? translator = null, DateTime? fromDate = null, DateTime? toDate = null)
            => Task.FromResult(new System.Collections.Generic.List<afs.Models.TranslationRecord>());
        public Task SaveRecordAsync(afs.Models.TranslationRecord record) => Task.CompletedTask;
    }

    [Fact]
    public async Task GetLeet_Returns_BadRequest_When_Text_Missing()
    {
        var controller = new TranslationController(new FakeTranslator(), new FakeRecordService());
        var result = await controller.GetLeet("", new System.Threading.CancellationToken());
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetLeet_Returns_Ok_With_Expected_Payload()
    {
        var controller = new TranslationController(new FakeTranslator(), new FakeRecordService());
        var action = await controller.GetLeet("abc", new System.Threading.CancellationToken());
        var ok = Assert.IsType<OkObjectResult>(action);
        var payload = ok.Value!;
        var type = payload.GetType();
        Assert.Equal("Leet", (string)type.GetProperty("translator")!.GetValue(payload)!);
        Assert.Equal("abc", (string)type.GetProperty("original")!.GetValue(payload)!);
        Assert.Equal("T:abc", (string)type.GetProperty("translated")!.GetValue(payload)!);
    }
}


