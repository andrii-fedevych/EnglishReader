using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using EnglishReader.Api.Dtos;
using EnglishReader.Api.Extension;
using EnglishReader.Api.Models;
using EnglishReader.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnglishReader.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
/// <summary>
/// Контролер для роботи з колодою Anki "English". Цей контролер надає методи для отримання карток з колоди Anki та перетворення їх у формат VocabularyResponse.
/// </summary>
public class AnkiController : ControllerBase
{
    private readonly IAnkiLoaderService _ankiLoaderService;

    public AnkiController(IAnkiLoaderService ankiLoaderService)
    {
        _ankiLoaderService = ankiLoaderService;
    }

    /// <summary>
    /// Просто повертає всі картки з колоди Anki "English" у форматі VocabularyResponse. Це просто як тестовий метод для перевірки роботи сервісу AnkiLoaderService.
    /// У реальному застосуванні цей метод може бути видалений або змінений.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCards()
    {
        var cards= await _ankiLoaderService.GetAllCardsAsync("English");
        return Ok(cards.Select(Response));
    }

    // [HttpGet("all")]
    // public async Task<IActionResult> GetAllCards()
    // {
    //     var cards = await _ankiLoaderService.GetAllCardsAsync("English");
    //     return Ok(cards.Select(Response));
    // }
    
    public static VocabularyResponse Response (AnkiLoaderService.AnkiCard word)
    {
        return new VocabularyResponse(
            Word: word.Fields.EnglishWord.Value,
            Translate: word.Fields.UkrainianWord.Value.DeleteSpaceSlashFromString(),
            EnglishSentences: word.Fields.SentencesEnglish.Value,
            UkrainianSentences: word.Fields.SentencesUkrainian.Value,
            Transcription: word.Fields.Transcript.Value,
            IsPracticed: word.Fields.IsPracticed,
            DateAdded: DateOnly.FromDateTime(DateTime.Now)
        );
    }
}
