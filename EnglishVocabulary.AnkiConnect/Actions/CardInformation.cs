using EnglishVocabulary.AnkiConnect.Models;

namespace EnglishVocabulary.AnkiConnect;

public class CardInformation
{
    private readonly AnkiConnect _ankiConnect;

    public CardInformation(AnkiConnect ankiConnect)
    {
        _ankiConnect = ankiConnect;
    }
    
    public async Task<long[]> FindCards(string query)
    {
        return await _ankiConnect.ConnectAsync<long[]>("findNotes", new { query });
    }

    public async Task<CardInfo[]> CardsInfo(long[] noteId)
    {
        return await _ankiConnect.ConnectAsync<CardInfo[]>("notesInfo", new { notes = new[] { noteId } });
    }
}