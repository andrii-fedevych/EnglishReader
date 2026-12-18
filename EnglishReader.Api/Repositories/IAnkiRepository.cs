using System.Threading.Tasks;

namespace EnglishReader.Api.Repositories;

public interface IAnkiRepository
{
    Task<T> AnkiConnectAsync<T>(string action, object? @params);
}
