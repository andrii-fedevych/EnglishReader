using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EnglishReader.Api.Dtos;

public record VocabularyRequest(
    [Required] [MaxLength(100)] string Word,
    [Required] string[] Translate,
    string EnglishSentences,
    [Required] string UkrainianSentences,
    string Transcription,
    [Required] bool IsPracticed,
    // день, коли слово почали вчити в Anki (перше повторення або сьогоднішня нова картка)
    DateOnly? StudyDate
);