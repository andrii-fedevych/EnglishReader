namespace EnglishReader.Api.Dtos;

public record PracticedResponse(
    int Id,
    string Word,
    bool IsPracticed
);