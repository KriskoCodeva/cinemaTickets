# CinemaTickets

Учебно ASP.NET Core MVC приложение за филми, актьори, продуценти и кина.

## Стартиране

.NET SDK е зададен в global.json. За локалната конфигурация е необходим Windows с SQL Server LocalDB.

```powershell
dotnet restore
dotnet build
dotnet run --project src/CinemaTickets/cinemaTickets.csproj
```

## История

- `baseline-net7`: оригиналната версия с .NET 7.
- [PR #11](https://github.com/KriskoCodeva/cinemaTickets/pull/11): upgrade към .NET 10.
- [Одит](docs/audit.md) и [проверки при upgrade](docs/upgrade-net10.md).

Критичните дефекти са документирани и предстои да бъдат покрити с регресионни тестове и поправени в отделни PR.


