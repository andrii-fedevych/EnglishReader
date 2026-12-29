namespace EnglishVocabulary.AnkiConnect.Interfaces;

public interface IInfoNamesAndIds
{
    Task<List<string>> GetNames();
    Task<List<DeckInfo>> GetIdsAndIds();
}