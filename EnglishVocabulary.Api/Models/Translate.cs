namespace EnglishVocabulary.Api.Models;

public class Translate
{
    public int Id { get; set; }
    public string TranslateText { get; set; } = string.Empty;
    public int WordId { get; set; }
    public Word Word { get; set; }
}