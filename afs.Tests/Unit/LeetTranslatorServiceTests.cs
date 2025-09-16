o sing System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace afs.Tests.Unit;

public class LeetTranslatorServiceTests
{
    private class FakeHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;
        public FakeHandler(HttpResponseMessage response) { _response = response; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(_response);
    }

    private class NoopRecordService : ITranslationRecordService
    {
        public Task<System.Collections.Generic.List<afs.Models.TranslationRecord>> GetRecordsAsync(string? a=null,string? b=null,System.DateTime? c=null,System.DateTime? d=null)
            => Task.FromResult(new System.Collections.Generic.List<afs.Models.TranslationRecord>());
        public Task SaveRecordAsync(afs.Models.TranslationRecord record) => Task.CompletedTask;
    }

    [Fact]
    public async Task TranslateAsync_Parses_Response()
    {
        var json = "{\n  \"contents\": { \"translated\": \"h3ll0\" }\n}";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json)
        };
        var http = new HttpClient(new FakeHandler(response))
        {
            BaseAddress = new System.Uri("https://api.funtranslations.com/translate/")
        };
        var service = new afs.Services.LeetTranslatorService(http, new NoopRecordService());

        var result = await service.TranslateAsync("hello");
        Assert.Equal("h3ll0", result);
    }

    [Fact]
    public async Task TranslateAsync_Throws_On_TooManyRequests()
    {
        var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
        var http = new HttpClient(new FakeHandler(response))
        {
            BaseAddress = new System.Uri("https://api.funtranslations.com/translate/")
        };
        var service = new afs.Services.LeetTranslatorService(http, new NoopRecordService());

        await Assert.ThrowsAsync<afs.Services.RateLimitExceededException>(() => service.TranslateAsync("hello"));
    }
}


