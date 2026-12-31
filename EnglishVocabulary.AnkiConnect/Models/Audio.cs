namespace EnglishVocabulary.AnkiConnect.Models;

public record Audio
{
    public string? Url { get; init; } 
    public string? Path { get; init; } 
    public required string Filename { get; init; }
    public required List<string> Fields { get; init; }
}