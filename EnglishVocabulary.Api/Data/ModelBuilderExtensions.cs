using System;
using EnglishVocabulary.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EnglishVocabulary.Api.Data;

public static class ModelBuilderExtensions
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Word>().HasData(
            new Word
            {
                Id = 1,
                WordText = "apple",
                Transcription = "/ˈæp.əl/",
                Status = StatusWord.None,
                Kind = KindWord.Word,
                DateAdded = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
            },
            new Word
            {
                Id = 2,
                WordText = "book",
                Transcription = "/bʊk/",
                Status = StatusWord.Today,
                Kind = KindWord.Word,
                DateAdded = new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero)
            },
            new Word
            {
                Id = 3,
                WordText = "run",
                Transcription = "/rʌn/",
                Status = StatusWord.Practice,
                Kind = KindWord.Word,
                DateAdded = new DateTimeOffset(2026, 1, 3, 0, 0, 0, TimeSpan.Zero)
            },
            new Word
            {
                Id = 4,
                WordText = "look forward to",
                Transcription = "/lʊk ˈfɔː.wəd tuː/",
                Status = StatusWord.Today,
                Kind = KindWord.Phrase,
                DateAdded = new DateTimeOffset(2026, 1, 4, 0, 0, 0, TimeSpan.Zero)
            },
            new Word
            {
                Id = 5,
                WordText = "break the ice",
                Transcription = "/breɪk ði aɪs/",
                Status = StatusWord.Practice,
                Kind = KindWord.Phrase,
                DateAdded = new DateTimeOffset(2026, 1, 5, 0, 0, 0, TimeSpan.Zero)
            }
        );

        modelBuilder.Entity<Translate>().HasData(
            new Translate { Id = 1, WordId = 1, TranslateText = "яблуко" },

            new Translate { Id = 2, WordId = 2, TranslateText = "книга" },
            new Translate { Id = 3, WordId = 2, TranslateText = "бронювати" },

            new Translate { Id = 4, WordId = 3, TranslateText = "бігти" },
            new Translate { Id = 5, WordId = 3, TranslateText = "керувати" },
            new Translate { Id = 6, WordId = 3, TranslateText = "працювати (про механізм)" },

            new Translate { Id = 7, WordId = 4, TranslateText = "з нетерпінням чекати" },
            new Translate { Id = 8, WordId = 4, TranslateText = "очікувати" },

            new Translate { Id = 9, WordId = 5, TranslateText = "розтопити лід" },
            new Translate { Id = 10, WordId = 5, TranslateText = "почати розмову" }
        );
    }
}
