using System;
using System.Collections.Generic;

namespace EnglishVocabulary.Api.Models;

public enum KindWord
{
    Word,
    Phrase
}
public enum StatusWord
{
    Today,
    None,
    Practice
}

public class Word
{
    public int Id { get; set; }
    public string WordText { get; set; } = string.Empty;
    public string Transcription { get; set; } = string.Empty;
    public StatusWord Status { get; set; } = StatusWord.None;
    public KindWord Kind { get; set; }
    public DateTimeOffset DateAdded { get; set; }
    public ICollection<Translate> Translates { get; set; } = new List<Translate>();

}