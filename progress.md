CinemaTickets – Progress
Текущ етап

Част 5 – Тестове

Завършено
Създаден xUnit проект CinemaTickets.Tests
Добавен проектът към solution
Добавен EF Core InMemory
Добавен Moq
Поправен ProducersService.Delete
Регресионен тест за ProducersService.Delete
Unit тестове за MoviesController
Details връща NotFound при несъществуващ Movie
Проверка на ModelState
dotnet test – 6 успешни теста
GitHub

Repository: https://github.com/KriskoCodeva/cinemaTickets

Branch: test/add-unit-tests

Следващи задачи
Инсталиране на Microsoft.AspNetCore.Mvc.Testing 10.*
Добавяне на public partial class Program { } в Program.cs
Интеграционни тестове с WebApplicationFactory<Program>
Използване на SQLite In-Memory
Тест GET /Movies връща HTTP 200
По избор – Coverlet за code coverage
Важно

При следващото продължение започваме директно от интеграционните тестове в Част 5.

Не започваме отначало. Запазваме текущия branch и досегашния код.