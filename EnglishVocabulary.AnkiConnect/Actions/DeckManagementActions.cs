namespace EnglishVocabulary.AnkiConnect;

public record DeckInfo(string Name, long Id);

public record DeckCards(string DeckName, long[] CardIds);

public class DeckManagementActions
{
    private readonly AnkiConnect _ankiConnect;

    public DeckManagementActions(AnkiConnect ankiConnect)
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
    
    public async Task<List<DeckCards>> GetDecks(long[] cardIds)
    {
        ArgumentNullException.ThrowIfNull(cardIds);

        var result = await _ankiConnect.ConnectAsync<Dictionary<string, long[]>>("getDecks", new { cards = cardIds });

        return result.Select(x => new DeckCards(x.Key, x.Value)).ToList();
    }
    
    public async Task<string> MoveCardsToDech(long[] cardIds, string deck)
    {
        ArgumentNullException.ThrowIfNull(cardIds);
        ArgumentException.ThrowIfNullOrWhiteSpace(deck); 

        var decks = await GetIdsAndIds();
        var deckExists = decks.Any(x => x.Name == deck);

        await _ankiConnect.ConnectAsync<object?>("changeDeck", new { cards = cardIds, deck });

        return deckExists
            ? $"Cards with IDs {string.Join(", ", cardIds)} have been moved to deck '{deck}' successfully."
            : $"DeckManagementActions '{deck}' did not exist and was created; cards with IDs {string.Join(", ", cardIds)} have been moved to it.";
    }
}