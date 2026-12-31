using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnglishReader.Api.Models;

namespace EnglishReader.Api.Repositories;

public interface IVocabularyRepository
{
    Task<IQueryable<Word>> GetVocabulary();
    Task<bool> WordExistsAsync(string wordText);
    Task AddWordAsync(Word word);
    Task<Dictionary<string, Word>> GetWordsByTextAsync();
    Task SaveChangesAsync();
    Task<Word> GetWordByIdAsync(int id);
}