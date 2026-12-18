using System;
using System.Collections.Generic;

namespace EnglishReader.Api.Models;

public class Word
{
    public int Id { get; set; }
    public string WordText { get; set; } = string.Empty;
    public string EnglishSentences { get; set; } = string.Empty;
    public string UkrainianSentences { get; set; } = string.Empty;
    public string Transcription { get; set; } = string.Empty;
    public string Audio { get; set; } = string.Empty;
    public bool IsPracticed { get; set; } = true;
    public DateOnly DateAdded { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    // день, коли синхронізація з Anki востаннє поставила слово в практику
    public DateOnly? PracticeDate { get; set; }
    public ICollection<Translate> Translates { get; set; } = new List<Translate>();
}