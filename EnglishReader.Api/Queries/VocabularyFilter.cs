using System;
using System.ComponentModel.DataAnnotations;

namespace EnglishReader.Api.Queries;

public class VocabularyFilter
{
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
    public bool? AddedToday { get; set; }
    public bool? AddedYesterday { get; set; }
    public bool? IsPracticed { get; set; }
    public WordSortBy Sort { get; set; }
    [Range(1, 100_000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}