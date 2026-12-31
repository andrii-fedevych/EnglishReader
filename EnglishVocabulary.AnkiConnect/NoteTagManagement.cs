using System.Reflection.Metadata;
using EnglishVocabulary.AnkiConnect.Models;

namespace EnglishVocabulary.AnkiConnect;

public class NoteTagManagement
{
    private readonly AnkiConnect _ankiConnect;

    public NoteTagManagement(AnkiConnect ankiConnect)
    {
        _ankiConnect = ankiConnect;
    }
    
    public async Task<string> AddTag(long[] noteIds, string tags)
    {
        ArgumentNullException.ThrowIfNull(noteIds);
        ArgumentException.ThrowIfNullOrWhiteSpace(tags);

        await _ankiConnect.ConnectAsync<object?>("addTags", new { notes = noteIds, tags });
        
        return $"Tags '{tags}' have been added to notes with IDs {string.Join(", ", noteIds)} successfully.";
    }

    public async Task<string> RemoveTag(long[] noteIds, string tags)
    {
        ArgumentNullException.ThrowIfNull(noteIds);
        ArgumentException.ThrowIfNullOrWhiteSpace(tags);

        await _ankiConnect.ConnectAsync<object?>("removeTags", new { notes = noteIds, tags });
        
        return $"Tags '{tags}' have been removed from notes with IDs {string.Join(", ", noteIds)} successfully.";
    }

    public async Task<string[]> GetTags()
    {
        return await _ankiConnect.ConnectAsync<string[]>("getTags", null);
    }
    
    public async Task<string[]> GetNoteTags(long noteId)
    {
        return await _ankiConnect.ConnectAsync<string[]>("getNoteTags", new { note = noteId });
    }
}