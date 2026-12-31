namespace EnglishVocabulary.AnkiConnect.Models;

public class NoteInfo
{
    public long NoteId { get; set; }
    public string ModelName { get; set; } = "";
    public string[] Tags { get; set; } = [];
    public Dictionary<string, NoteField> Fields { get; set; } = [];
    public long[] Cards { get; set; } = [];
}

public class NoteField
{
    public string Value { get; set; } = "";
    public int Order { get; set; }
}