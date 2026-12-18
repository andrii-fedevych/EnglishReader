using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EnglishReader.Api.Controllers;
using EnglishReader.Api.Dtos;
using EnglishReader.Api.Models;
using EnglishReader.Api.Queries;

namespace EnglishReader.Api.Services;

public interface IVocabularyService
{
    Task<List<Word>> GetVocabulary(VocabularyFilter vocabularyFilte);
    Task<int> SyncVocabulary(List<VocabularyRequest> requests);
    Task<Word> GetWordByIdAsync(int id);
}
