using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnglishReader.Api.Dtos;
using EnglishReader.Api.Extension;
using EnglishReader.Api.Models;
using EnglishReader.Api.Queries;
using EnglishReader.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnglishReader.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
/// <summary>
/// Контролер для роботи зі словником користувача. Дозволяє отримати всі слова, експортувати словник з Anki та синхронізувати його зі словником користувача.
/// </summary>
public class VocabularyController : ControllerBase
{
    private readonly IVocabularyService _service;
    private readonly IAnkiLoaderService _ankiLoaderService;

    public VocabularyController(IVocabularyService service, IAnkiLoaderService ankiLoaderService)
    {
        _service = service;
        _ankiLoaderService = ankiLoaderService;
    }
    /// <summary>
    /// Повертає всі слова у форматі VocabularyResponse. Це основний метод для отримання словника користувача. Можна використовувати параметри запиту для фільтрації (VocabularyFilter) результатів.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllWords([FromQuery] VocabularyFilter vocabularyFilter)
    {
        var words = await _service.GetVocabulary(vocabularyFilter);
        return Ok(words.Select(Response));
    }
    /// <summary>
    /// Експортує словник з Anki до системи. Цей метод отримує всі картки з колоди Anki "English" та синхронізує їх зі словником користувача. Повертає повідомлення про кількість успішно синхронізованих слів.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ExportVocabulary()
    {
        var words = await _ankiLoaderService.GetAllCardsAsync("English");
        
        var requests = words.Select(word => new VocabularyRequest(
            Word: word.Fields.EnglishWord.Value,
            Translate: word.Fields.UkrainianWord.Value.StripHtml().Split('/').Select(t => t.Trim()).ToArray(),
            EnglishSentences: word.Fields.SentencesEnglish.Value,
            UkrainianSentences: word.Fields.SentencesUkrainian.Value,
            Transcription: word.Fields.Transcript.Value,
            IsPracticed: word.Fields.IsPracticed,
            StudyDate: word.Fields.StudyDate
        )).ToList();
        
        int count = await _service.SyncVocabulary(requests);
        
        return Ok("Успішно синхронізовано " + count + " слів до словника.");
    }
    
    public static VocabularyResponse Response (Word word)
    {
        return new VocabularyResponse(
            Word: word.WordText,
            Translate: word.Translates.Select(t => t.TranslateText).ToArray(),
            EnglishSentences: word.EnglishSentences,
            UkrainianSentences: word.UkrainianSentences,
            Transcription: word.Transcription,
            IsPracticed: word.IsPracticed,
            DateAdded: word.DateAdded,
            Id: word.Id
        );
    }
}