using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using EnglishReader.Api.Repositories;

namespace EnglishReader.Api.Services;

public class AnkiLoaderService : IAnkiLoaderService
{
    private readonly IAnkiRepository _ankiRepository;

    public AnkiLoaderService(IAnkiRepository ankiRepository)
    {
        _ankiRepository = ankiRepository;
    }

    public record AnkiCardInfo(string Value);
    public record AnkiField(
        AnkiCardInfo EnglishWord,
        AnkiCardInfo UkrainianWord,
        AnkiCardInfo SentencesEnglish,
        AnkiCardInfo SentencesUkrainian,
        AnkiCardInfo Transcript,
        AnkiCardInfo Audio,
        [property: JsonIgnore] bool IsPracticed
    );
    public record AnkiCard(long CardId, long Note, long Due, AnkiField Fields);
    public record AnkiDeckStats([property: JsonPropertyName("new_count")] int NewCount);

    public async Task<IEnumerable<AnkiCard>> GetAllCardsAsync(string deck)
    {
        // всі картки колоди
        var allIds = await _ankiRepository.AnkiConnectAsync<long[]>("findCards",
            new { query = $"\"deck:{deck}\"" });
        if (allIds.Length == 0)
            return [];

        var cardInfos = await _ankiRepository.AnkiConnectAsync<AnkiCard[]>("cardsInfo",
            new { cards = allIds.Distinct() });

        // сьогодні: повторення (is:due / rated:1)
        var todayIds = (await _ankiRepository.AnkiConnectAsync<long[]>("findCards",
            new { query = $"\"deck:{deck}\" (is:due OR rated:1)" })).ToHashSet();

        // сьогодні: нові картки, які Anki видає з урахуванням денного ліміту
        var stats = await _ankiRepository.AnkiConnectAsync<Dictionary<string, AnkiDeckStats>>(
            "getDeckStats", new { decks = new[] { deck } });
        var newToday = stats.Values.Sum(d => d.NewCount);
        if (newToday > 0)
        {
            var newIds = (await _ankiRepository.AnkiConnectAsync<long[]>("findCards",
                new { query = $"\"deck:{deck}\" is:new" })).ToHashSet();
            // Anki показує нові картки в порядку позиції (due)
            todayIds.UnionWith(cardInfos
                .Where(c => newIds.Contains(c.CardId))
                .OrderBy(c => c.Due)
                .Take(newToday)
                .Select(c => c.CardId));
        }

        // одна нота = дві картки (пряма і зворотна): слово одне,
        // IsPracticed = true, якщо хоча б одна з його карток сьогодні на повторенні/нова
        return cardInfos
            .GroupBy(c => c.Note)
            .Select(g => g.First() with
            {
                Fields = g.First().Fields with { IsPracticed = g.Any(c => todayIds.Contains(c.CardId)) }
            })
            .ToList();
    }

    // public async Task<IEnumerable<AnkiCard>> GetAllCardsAsync(string deck)
    // {
    //     var ids = await _ankiRepository.AnkiConnectAsync<long[]>("findCards",
    //         new { query = $"\"deck:{deck}\"" });
    //     var cardInfos = await _ankiRepository.AnkiConnectAsync<AnkiCard[]>("cardsInfo",
    //         new { cards = ids.Distinct() });
    //     return cardInfos.DistinctBy(c => c.Note);
    // }
}
