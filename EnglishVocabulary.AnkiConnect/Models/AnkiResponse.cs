namespace EnglishVocabulary.AnkiConnect.Models;

public class AnkiResponse<T>
{
    public string? Error { get; set; }
    public T? Result { get; set; }
}