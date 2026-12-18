using System;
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
        [property: JsonIgnore] bool IsPracticed,
        [property: JsonIgnore] DateOnly? StudyDate
    );
    public record AnkiReview(long Id);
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

        // перше повторення кожної картки (id запису в revlog = час у мс) — день, коли слово почали вчити
        var reviews = await _ankiRepository.AnkiConnectAsync<Dictionary<string, AnkiReview[]>>(
            "getReviewsOfCards", new { cards = allIds.Distinct().Select(id => id.ToString()) });
        var firstStudied = reviews
            .Where(r => r.Value.Length > 0)
            .ToDictionary(
                r => long.Parse(r.Key),
                r => DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeMilliseconds(r.Value.Min(x => x.Id)).LocalDateTime));
        var today = DateOnly.FromDateTime(DateTime.Now);

        // одна нота = дві картки (пряма і зворотна): слово одне,
        // IsPracticed = true, якщо хоча б одна з його карток сьогодні на повторенні/нова;
        // StudyDate — найраніше перше повторення, а для ще не вивченої сьогоднішньої нової картки — сьогодні
        return cardInfos
            .GroupBy(c => c.Note)
            .Select(g =>
            {
                var studied = g.Where(c => firstStudied.ContainsKey(c.CardId))
                    .Select(c => (DateOnly?)firstStudied[c.CardId]).Min();
                var isToday = g.Any(c => todayIds.Contains(c.CardId));
                return g.First() with
                {
                    Fields = g.First().Fields with
                    {
                        IsPracticed = isToday,
                        StudyDate = studied ?? (isToday ? today : null)
                    }
                };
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
