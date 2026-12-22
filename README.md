# CinemaTickets

[![CI](https://github.com/KriskoCodeva/cinemaTickets/actions/workflows/ci.yml/badge.svg)](https://github.com/KriskoCodeva/cinemaTickets/actions/workflows/ci.yml)

Учебно ASP.NET Core MVC приложение (.NET 10) за филми, актьори, продуценти и кина. Всеки може да разглежда и търси. Само администраторът добавя, променя и изтрива.

## Стартиране

Нужни са .NET SDK (версията е в `global.json`) и Windows с SQL Server LocalDB.

1. Задайте администратор. Данните се пазят на вашия компютър, извън репото:

   ```powershell
   dotnet user-secrets set "Admin:Email" "admin@example.com" --project src/CinemaTickets
   dotnet user-secrets set "Admin:Password" "<вашата парола>" --project src/CinemaTickets
   ```

   Паролата трябва да е поне 8 знака, с малка и главна буква, цифра и специален знак.

2. Стартирайте:

   ```powershell
   dotnet run --project src/CinemaTickets --launch-profile https
   ```

При първото стартиране в Development приложението само създава базата `CinemaTicketsDb` и добавя примерни данни. Старата локална база `CinemaTickets` е правена с `EnsureCreated` и вече не се използва.

## Тестове

```powershell
dotnet test
```

Тестовете използват SQLite в паметта, затова не им трябва SQL Server.

## Структура

| Папка | Съдържание |
| --- | --- |
| `src/CinemaTickets/Controllers` | Приемат заявките и избират изглед |
| `src/CinemaTickets/Data/Services` | Работа с базата: `EntityService<T>` за актьори, продуценти и кина, `MoviesService` за филми |
| `src/CinemaTickets/Models` | Таблиците в базата |
| `src/CinemaTickets/Models/Forms` | Полетата и проверките на формите |
| `tests/CinemaTickets.Tests` | Unit и интеграционни тестове |

## Промяна на модел

След промяна в `Models` създайте миграция:

```powershell
dotnet ef migrations add <Име> --project src/CinemaTickets
```

Извън Development миграциите не се пускат сами. Изпълнете `dotnet ef database update` и задайте `ConnectionStrings__DefaultConnection` като променлива на средата.

## Преди и след

| Преди | След |
| --- | --- |
| .NET 7, без тестове | .NET 10, автоматични тестове и CI |
| `/Movies` дава грешка | Филмите се виждат, търсят, добавят, променят и изтриват |
| Изтриване на продуцент трие актьор | Трие се само избраният продуцент |
| Търсене само по пълно заглавие | Търсене по част от заглавие или описание, в базата |
| Всеки може да променя данните | Промени прави само администратор, с CSRF защита |
| Три еднакви сървиса | Един общ `EntityService<T>` |
| `EnsureCreated` заедно с миграции | Само миграции |

## Документи

- [Одит на дефектите и статус](docs/audit.md)
- [Проверки при upgrade към .NET 10](docs/upgrade-net10.md)
- Таг `baseline-net7`: оригиналната версия
