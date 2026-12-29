using EnglishVocabulary.AnkiConnect.Interfaces;

namespace EnglishVocabulary.AnkiConnect;

public record DeckInfo(string Name, long Id);

public class Deck : IInfoNamesAndIds
{
    private readonly AnkiConnect _ankiConnect;

    public Deck(AnkiConnect ankiConnect)
    {
        _ankiConnect = ankiConnect;
    }

    public async Task<List<string>> GetNames()
    {
        return (await _ankiConnect.ConnectAsync<List<string>>("deckNames", null)).ToList();
    }

    public async Task<List<DeckInfo>> GetIdsAndIds()
    {
        return (await _ankiConnect.ConnectAsync<Dictionary<string, long>>("deckNamesAndIds", null)).Select(x => new DeckInfo(x.Key, x.Value)).ToList();
    }
}