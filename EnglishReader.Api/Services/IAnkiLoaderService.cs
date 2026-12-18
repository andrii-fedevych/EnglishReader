using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnglishReader.Api.Services;

public interface IAnkiLoaderService
{
    // Task<IEnumerable<AnkiLoaderService.AnkiCard>> GetTodayWordsAsync(string deck);
    Task<IEnumerable<AnkiLoaderService.AnkiCard>> GetAllCardsAsync(string deck);
}
