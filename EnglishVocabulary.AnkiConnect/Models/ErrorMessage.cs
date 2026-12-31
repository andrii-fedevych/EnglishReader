namespace EnglishVocabulary.AnkiConnect.Models;

public class ErrorMessage
{
    public string? Error { get; set; }
    public string? Message { get; set; }

    public static ErrorMessage SetMessage(string? error, string? message)
    {
        return new ErrorMessage() {
            Error = error,
            Message = message
        };
    }
}