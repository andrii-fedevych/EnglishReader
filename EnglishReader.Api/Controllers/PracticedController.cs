using System;
using System.Linq;
using System.Threading.Tasks;
using EnglishReader.Api.Dtos;
using EnglishReader.Api.Models;
using EnglishReader.Api.Queries;
using EnglishReader.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace EnglishReader.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
/// <summary>
/// Контролер для роботи зі словником користувача. Дозволяє отримати всі слова, експортувати словник з Anki та синхронізувати його для практики.
/// Це основний контролер для роботи практики слів користувачем. Він дозволяє отримати всі слова, які були позначені як "практиковані" (IsPracticed = true),
/// а також позначити слово як "практиковане" або "потрібно практикувати" (IsPracticed = true) за його ідентифікатором (id).
/// </summary>
public class PracticedController : ControllerBase
{
    private readonly IVocabularyService _service;
    private readonly IPracticedServices _practicedServices;
    private readonly IAnkiLoaderService _ankiLoaderService;

    public PracticedController(IVocabularyService service, IAnkiLoaderService ankiLoaderService, IPracticedServices practicedServices)
    {
        _service = service;
        _ankiLoaderService = ankiLoaderService;
        _practicedServices = practicedServices;
    }
    /// <summary>
    /// Повертає всі слова, які були позначені як "практиковані" (IsPracticed = true) у форматі PracticedResponse.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetPracticedWords([FromQuery] VocabularyFilter vocabularyFilter)
    {
        vocabularyFilter.IsPracticed = true;
        
        var words = await _service.GetVocabulary(vocabularyFilter);
        
        return Ok(words.Select(Response));
    }
    /// <summary>
    /// Позначає слово як "практиковане" або "потрібно практикувати" (IsPracticed = true) за його ідентифікатором (id).
    /// </summary>
    [HttpPost("{id:int}")]
    public async Task<IActionResult> MarkWordAsPracticed(int id)
    {
        var word = await _service.GetWordByIdAsync(id);
        try
        {
            await _practicedServices.SetPracticedAsync(word);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }

        return Ok(Response(word));
    }
    
    public static PracticedResponse Response (Word word)
    {
        return new PracticedResponse(
            Id: word.Id,
            Word: word.WordText,
            IsPracticed: word.IsPracticed
        );
    }
}