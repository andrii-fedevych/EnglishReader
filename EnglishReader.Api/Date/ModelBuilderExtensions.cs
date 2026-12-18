using System;
using EnglishReader.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EnglishReader.Api.Date;

public static class ModelBuilderExtensions
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Word>().HasData(
            new Word
            {
                Id = 1,
                WordText = "apple",
                EnglishSentences = "I eat an apple every morning.",
                UkrainianSentences = "Я їм яблуко щоранку.",
                Transcription = "/ˈæp.əl/",
                Audio = "",
                IsPracticed = false,
                DateAdded = new DateOnly(2026, 1, 1)
            },
            new Word
            {
                Id = 2,
                WordText = "book",
                EnglishSentences = "She is reading a book.",
                UkrainianSentences = "Вона читає книгу.",
                Transcription = "/bʊk/",
                Audio = "",
                IsPracticed = false,
                DateAdded = new DateOnly(2026, 1, 2)
            },
            new Word
            {
                Id = 3,
                WordText = "run",
                EnglishSentences = "I run in the park every day.",
                UkrainianSentences = "Я бігаю в парку щодня.",
                Transcription = "/rʌn/",
                Audio = "",
                IsPracticed = false,
                DateAdded = new DateOnly(2026, 1, 3)
            },
            new Word
            {
                Id = 4,
                WordText = "beautiful",
                EnglishSentences = "What a beautiful day!",
                UkrainianSentences = "Який гарний день!",
                Transcription = "/ˈbjuː.tɪ.fəl/",
                Audio = "",
                IsPracticed = false,
                DateAdded = new DateOnly(2026, 1, 4)
            },
            new Word
            {
                Id = 5,
                WordText = "house",
                EnglishSentences = "They live in a big house.",
                UkrainianSentences = "Вони живуть у великому будинку.",
                Transcription = "/haʊs/",
                Audio = "",
                IsPracticed = false,
                DateAdded = new DateOnly(2026, 1, 5)
            }
        );

        modelBuilder.Entity<Translate>().HasData(
            new Translate { Id = 1, WordId = 1, TranslateText = "яблуко" },

            new Translate { Id = 2, WordId = 2, TranslateText = "книга" },
            new Translate { Id = 3, WordId = 2, TranslateText = "бронювати" },

            new Translate { Id = 4, WordId = 3, TranslateText = "бігти" },
            new Translate { Id = 5, WordId = 3, TranslateText = "керувати" },
            new Translate { Id = 6, WordId = 3, TranslateText = "працювати (про механізм)" },

            new Translate { Id = 7, WordId = 4, TranslateText = "гарний" },
            new Translate { Id = 8, WordId = 4, TranslateText = "красивий" },

            new Translate { Id = 9, WordId = 5, TranslateText = "будинок" },
            new Translate { Id = 10, WordId = 5, TranslateText = "дім" }
        );
    }
}
