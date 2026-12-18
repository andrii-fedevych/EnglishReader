using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using EnglishReader.Api.Controllers;
using EnglishReader.Api.Dtos;
using EnglishReader.Api.Extension;
using EnglishReader.Api.Models;
using EnglishReader.Api.Queries;
using EnglishReader.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EnglishReader.Api.Services;

public class VocabularyService : IVocabularyService
{
    private readonly IVocabularyRepository _repository;

    public VocabularyService(IVocabularyRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Word>> GetVocabulary(VocabularyFilter vocabularyFilter)
    {
        var query =  await _repository.GetVocabulary();
        
        if (vocabularyFilter.DateFrom.HasValue)
            query = query.Where(w => w.DateAdded >= vocabularyFilter.DateFrom.Value);
        if (vocabularyFilter.DateTo.HasValue)
            query = query.Where(w => w.DateAdded <= vocabularyFilter.DateTo.Value);
        if (vocabularyFilter.AddedToday.HasValue)
            query = query.Where(w => w.DateAdded == DateOnly.FromDateTime(DateTime.Now));
        if (vocabularyFilter.AddedYesterday.HasValue)
            query = query.Where(w => w.DateAdded == DateOnly.FromDateTime(DateTime.Now.AddDays(-1)));
        if(vocabularyFilter.IsPracticed.HasValue)
            query = query.Where(w => w.IsPracticed == vocabularyFilter.IsPracticed.Value);
        
        switch (vocabularyFilter.Sort)
        {
            case WordSortBy.DateAdded:
                query = query.OrderByDescending(w => w.DateAdded);
                break;
        }

        return await query
            .Skip((vocabularyFilter.Page - 1) * vocabularyFilter.PageSize)
            .Take(vocabularyFilter.PageSize)
            .ToListAsync();
    }

    public async Task<int> SyncVocabulary(List<VocabularyRequest> requests)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var existing = await _repository.GetWordsByTextAsync();
        int count = 0;
        foreach (var request in requests)
        {
            var wordText = request.Word.StripHtml();
            if (existing.TryGetValue(wordText, out var word))
            {
                // дата додавання = день, коли слово почали вчити в Anki
                if (request.StudyDate is { } studyDate)
                    word.DateAdded = studyDate;

                // Anki сьогодні дає це слово: ставимо в практику (раз на день, щоб
                // повторна синхронізація не повертала вже пройдені сьогодні слова).
                // Слова з минулих днів, які ще не пройдені, НЕ знімаємо з практики.
                if (request.IsPracticed && word.PracticeDate != today)
                {
                    word.IsPracticed = true;
                    word.PracticeDate = today;
                }
                continue;
            }

            count++;

            word = new Word
            {
                WordText = wordText,
                Translates = request.Translate
                    .Select(t => t.StripHtml())
                    .Where(t => t.Length > 0)
                    .Select(t => new Translate { TranslateText = Truncate(t, 500) })
                    .ToList(),
                EnglishSentences = Truncate(request.EnglishSentences.StripHtml(), 1500),
                UkrainianSentences = Truncate(request.UkrainianSentences.StripHtml(), 1500),
                Transcription = Truncate(request.Transcription.StripHtml(), 350),
                IsPracticed = request.IsPracticed,
                PracticeDate = request.IsPracticed ? today : null,
                DateAdded = request.StudyDate ?? today
            };
            existing[wordText] = word;
            await _repository.AddWordAsync(word);
        }

        await _repository.SaveChangesAsync();
        return count;
    }

    public async Task<Word> GetWordByIdAsync(int id)
    {
        return await _repository.GetWordByIdAsync(id);
    }

    // Ліміти довжини з EntityTypeConfiguration, щоб SaveChanges не падав
    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];
}
