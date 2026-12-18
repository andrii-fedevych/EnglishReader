# EnglishReader

Застосунок для вивчення англійських слів. Він імпортує картки з колоди Anki «English»
(слово, переклад, транскрипція, приклади речень), зберігає їх у базі даних
і дає переглядати й тренувати слова.

## Можливості
- Імпорт і синхронізація словника з Anki
- Перегляд словника з фільтрами, сортуванням і пагінацією
- Режим практики: позначка слів як «практикованих»

## Технології
- **Backend:** ASP.NET Core (.NET 10), Entity Framework Core, SQL Server, Swagger
- **Frontend:** React 19, TypeScript, Vite

## Запуск
```bash
# API
cd EnglishReader.Api
dotnet ef database update
dotnet run

# Web
cd EnglishReader.Web
npm install
npm run dev
