using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using EnglishVocabulary.AnkiConnect.Exceptions;
using EnglishVocabulary.AnkiConnect.Models;

namespace EnglishVocabulary.AnkiConnect;

public class AnkiConnect
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerOptions.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _httpClient;
    public int Version { get; set; } = 5;
    
    public AnkiConnect(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("http://localhost:8765");
    }
    
    public async Task<T> ConnectAsync<T>(string action, object? @params = null)
    {
        var obj = new { action, @params, version = Version };
        
        var json = JsonSerializer.Serialize(obj, JsonOptions);
        
        StringContent body = new StringContent(json, Encoding.UTF8, "application/json");
        
        HttpResponseMessage response;
        try
        {
            response = await _httpClient.PostAsync("/", body);
        }
        catch (HttpRequestException ex)
        {
            throw new FailedAnkiConnectException(
                $"Failed to connect to AnkiConnect. Make sure Anki is running with the AnkiConnect add-on. {ex.Message}");
        }

        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new FailedAnkiConnectException(
                $"AnkiConnect returned HTTP {(int)response.StatusCode} for action '{action}'.");

        AnkiResponse<T>? ankiResponse;
        try
        {
            ankiResponse = JsonSerializer.Deserialize<AnkiResponse<T>>(content, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new FailedAnkiConnectException(
                $"Could not parse AnkiConnect response for action '{action}': {ex.Message}");
        }

        if (ankiResponse is null)
            throw new FailedAnkiConnectException($"AnkiConnect returned an empty response for action '{action}'.");

        if (!string.IsNullOrWhiteSpace(ankiResponse.Error))
            throw new FailedAnkiConnectException($"AnkiConnect action '{action}' failed: {ankiResponse.Error}");

        return ankiResponse.Result!;
    }
}