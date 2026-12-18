using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EnglishReader.Api.Repositories;

public class AnkiRepository : IAnkiRepository
{
    private readonly HttpClient _httpClient;

    public AnkiRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public record AnkiResponse<T>(T? Result, string Error);

    public async Task<T> AnkiConnectAsync<T>(string action, object? @params)
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        
        var json = JsonSerializer.Serialize(new { action, version = 6, @params }, options);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(string.Empty, content);
        
        var result = await response.Content.ReadAsStringAsync();
        var data =  JsonSerializer.Deserialize<AnkiResponse<T>>(result, options);
        
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Anki: {data.Error}");
        
        return data.Result;
    }
}
