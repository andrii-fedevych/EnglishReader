using System.Threading.Tasks;
using EnglishReader.Api.Models;

namespace EnglishReader.Api.Services;

public interface IPracticedServices
{
    Task<Word> SetPracticedAsync(Word word);
}