using System.Linq;

namespace EnglishReader.Api.Extension;

public static class DeleteSpaceSlash
{
    public static string[] DeleteSpaceSlashFromString(this string input)
    {
        return input.Split("/").Select(w => w.Trim()).ToArray();
    }
}