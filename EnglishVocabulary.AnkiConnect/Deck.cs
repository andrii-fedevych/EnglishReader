using EnglishVocabulary.AnkiConnect.Exceptions;
using EnglishVocabulary.AnkiConnect.Interfaces;
using EnglishVocabulary.AnkiConnect.Models;

namespace EnglishVocabulary.AnkiConnect;

public record DeckInfo(string Name, long Id);

public class Deck : IInfoNamesAndIds
{
    private readonly AnkiConnect _ankiConnect;

    public Deck(AnkiConnect ankiConnect)
    {
        _ankiConnect = ankiConnect;
    }

    public async Task<List<string>> GetNames() =>
        (await _ankiConnect
            .ConnectAsync<List<string>>("deckNames", null))
        .ToList();

    public async Task<List<DeckInfo>> GetIdsAndIds() =>
        (await _ankiConnect
            .ConnectAsync<Dictionary<string, long>>("deckNamesAndIds", null))
        .Select(x => new DeckInfo(x.Key, x.Value))
        .ToList();

    public async Task<List<DeckInfo>> GetDecks(long[] cardIds)
    {
        var @params = new { cards = cardIds };
        
        var result = await _ankiConnect.ConnectAsync<Dictionary<string, long[]>>("getDecks", @params);
        
        return result.Select(x => new DeckInfo(x.Key, x.Value[0])).ToList();
    }
    
    public async Task<string> MoveCardsToDech(long[] cardIds, string deck)
    {
        var @params = new {cards = cardIds, deck = deck};
        
        string result = string.Empty;

        if (!GetIdsAndIds().Result.Select(x => x.Name == deck).Any())
        {
            result = await _ankiConnect.ConnectAsync<string>("changeDeck", @params);
            return $"This deck will be created automatically when moving cards to it";
        }
        
        result = await _ankiConnect.ConnectAsync<string>("changeDeck", @params);
        return $"Cards with IDs {string.Join(", ", cardIds)} have been moved to deck '{deck}' successfully.";
    }
}