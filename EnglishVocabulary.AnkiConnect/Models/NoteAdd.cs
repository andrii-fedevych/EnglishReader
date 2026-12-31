namespace EnglishVocabulary.AnkiConnect.Models;

public class NoteAdd
{
    public string DeckName { get; set; }
    public string ModelName { get; set; }
    public Dictionary<string, object> Fields { get; set; }
    public List<string> Tags { get; set; } = new List<string>();
    public Audio? Audio { get; set; }
}