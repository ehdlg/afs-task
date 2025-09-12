using System.Text.Json.Serialization;

namespace afs.Models.External;

public class FunTranslationsResponse
{
    [JsonPropertyName("success")]
    public SuccessDto Success { get; set; }

    [JsonPropertyName("contents")]
    public ContentsDto Contents { get; set; }
}

public class SuccessDto
{
    [JsonPropertyName("total")]
    public int Total { get; set; }
}

public class ContentsDto
{
    [JsonPropertyName("translation")]
    public string Translation { get; set; } // e.g. "leetspeak"

    [JsonPropertyName("text")]
    public string Text { get; set; }        // texto original

    [JsonPropertyName("translated")]
    public string Translated { get; set; }  // resultado traducido
}
