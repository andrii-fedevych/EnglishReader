using System;
using System.ComponentModel.DataAnnotations;

namespace EnglishReader.Api.Dtos;

public record VocabularyResponse(
    [Required] [MaxLength(100)] string Word,
    string[] Translate,
    string EnglishSentences,
    string UkrainianSentences,
    string Transcription,
    bool IsPracticed,
    DateOnly DateAdded,
    int Id = 0
);