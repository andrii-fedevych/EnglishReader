namespace EnglishVocabulary.AnkiConnect.Exceptions;

public class FailedAnkiConnectException : Exception
{
    public FailedAnkiConnectException(string message) : base(message) { }
}