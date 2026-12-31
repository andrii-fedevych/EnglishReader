using EnglishVocabulary.AnkiConnect.Interfaces;

namespace EnglishVocabulary.AnkiConnect.Models;

public class NoteManagement
{
    public string DeckName { get; set; }
    public string ModelName { get; set; }
    public Dictionary<string, object> Fields { get; set; }
    public List<string> Tags { get; set; } = new List<string>();
    public Audio? Audio { get; set; }
}
public class NoteManagementActions
{
    private readonly AnkiConnect _ankiConnect;

    public NoteManagementActions(AnkiConnect ankiConnect)
    {
        _ankiConnect = ankiConnect;
    }
    
    public async Task AddNote(Dictionary<string, object> fields, List<string> tags, Audio? audio)
    {
        var note = new NoteManagement()
        {
            DeckName = "English Vocabulary",
            ModelName = "Базовий",
            Fields = fields,
            Tags = tags,
            Audio = audio
        };

        await _ankiConnect.ConnectAsync<long>("addNote", new {note});
    }
    public async Task AddNote(string deckName, string modelName, Dictionary<string, object> fields, List<string> tags, Audio? audio)
    {
        var note = new NoteManagement()
        {
            DeckName = deckName,
            ModelName = modelName,
            Fields = fields,
            Tags = tags,
            Audio = audio
        };
        
        ArgumentNullException.ThrowIfNull(note);
        
        await _ankiConnect.ConnectAsync<long>("addNote", new {note});
    }
    public async Task<long?[]> AddNotes(List<NoteManagement> notes)
    {
        ArgumentNullException.ThrowIfNull(notes);
        if (notes.Count == 0) return [];

        return await _ankiConnect.ConnectAsync<long?[]>("addNotes", new {notes});
    }
    
    // Це метод для перевірки, чи можна додати нотатки до Anki. Він приймає список нотаток і повертає масив булевих значень,
    // де кожне значення вказує, чи можна додати відповідну нотатку.
    // Використовується для перевірки перед додаванням нотаток, щоб уникнути помилок або конфліктів.
    public async Task<bool[]> CanAddNotes(List<NoteManagement> notes)
    {
        ArgumentNullException.ThrowIfNull(notes);
        if (notes.Count == 0) return [];

        return await _ankiConnect.ConnectAsync<bool[]>("canAddNotes", new {notes});
    }
}