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
        
        var response = await _httpClient.PostAsync("/", body);

        var content = await response.Content.ReadAsStringAsync();

        var ankiResponse = JsonSerializer.Deserialize<AnkiResponse<T>>(content, JsonOptions);
        
        if (!response.IsSuccessStatusCode || !string.IsNullOrWhiteSpace(ankiResponse.Error))
            throw new FailedAnkiConnectException($"Failed to connect to AnkiConnect. Error: {ankiResponse.Error}");
        
        return ankiResponse.Result;
    }
}