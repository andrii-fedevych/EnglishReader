namespace EnglishVocabulary.AnkiConnect.Models;

public class NoteQuerying 
{
    private readonly AnkiConnect _ankiConnect;

    public NoteQuerying(AnkiConnect ankiConnect)
    {
        _ankiConnect = ankiConnect;
    }
    
    public async Task<long[]> FindNotes(string query)
    {
        return await _ankiConnect.ConnectAsync<long[]>("findNotes", new { query });
    }

    public async Task<NoteInfo> NotesInfo(long[] noteId)
    {
        return await _ankiConnect.ConnectAsync<NoteInfo>("notesInfo", new { notes = new[] { noteId } });
    }
}