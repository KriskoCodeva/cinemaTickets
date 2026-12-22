# Одит на CinemaTickets

## Обхват

Статичен преглед на предоставения архив `cinemaTickets (1).rar` от 08.12.2026 г. Приложението не е стартирано и не са изпълнявани тестове. Посочените последствия са изведени от кода; не представляват отчет от изпълнение.

В този архив уеб проектът е в `cinemaTickets/cinemaTickets/` (папката с `Program.cs` и `cinemaTickets.csproj`). След преместването му по условието пътищата по-долу сочат към `src/CinemaTickets/`. Номерата на редовете са от оригиналния код.

Описанията по-долу са от първоначалния преглед. Текущото състояние е в раздел [Статус след рефакторинга](#статус-след-рефакторинга). Приоритетите са оценка за реда на работа: P1 — основна функционалност/сигурност, P2 — надеждност, P3 — поддръжка и интерфейс.

## Статус след рефакторинга

| ID | Статус | Как е поправен | Проверка |
| --- | --- | --- | --- |
| BUG-01 | Поправен | Общият `EntityService<T>` трие само от своята таблица | `ProducersServiceTests` |
| BUG-02 | Поправен | `IMoviesService` е регистриран в `Program.cs` | `PagesTests` |
| BUG-03 | Поправен | Всеки запис се изчаква с `await` | `ProducersServiceTests` |
| BUG-04 | Поправен | POST Edit е асинхронен и изчаква записа | `FormsTests` |
| BUG-05 | Поправен | Връща се 404 със собствена страница | `PagesTests` |
| BUG-06 | Поправен | `DeleteAsync` връща `false`, контролерът връща 404 | `ProducersServiceTests` |
| BUG-07 | Поправен | Добавен е `Movies/Details` с проверка за липсващ филм | `PagesTests`, `MoviesControllerTests` |
| BUG-08 | Поправен | Movies/Edit е реализиран. Връзката към Orders е премахната, защото няма поръчки | `PagesTests` |
| BUG-09 | Поправен | Търсене с `Contains` в заявката към базата | `MoviesServiceTests` |
| BUG-10 | Поправен | `GetByIdAsync` зарежда кино, продуцент и актьори | `MoviesServiceTests` |
| SEC-01 | Поправен | Глобален `AutoValidateAntiforgeryToken` | `FormsTests` |
| SEC-02 | Поправен | Identity с `ApplicationUser`, вход и роля Admin | `PagesTests` |
| SEC-03 | Поправен | Сравняват се id от адреса (`[FromRoute]`) и от формата | `FormsTests`, `ActorsControllerTests` |
| ARCH-01 | Поправен | Формите използват модели от `Models/Forms` | `MovieFormModelTests` |
| ARCH-02 | Поправен | Един `EntityService<T>`. Контролерите остават отделни, за да са лесни за четене | Всички тестове |
| ARCH-03 | Поправен | Общ базов клас `Person`, таблиците остават две | `MigrationsTests` |
| DATA-01 | Поправен | Само миграции. `EnsureCreated` остава единствено в тестовете | `MigrationsTests` |
| DATA-02 | Поправен | Примерни данни само в Development, с връзки към обекти | `PagesTests` |
| DATA-03 | Поправен | Локални изображения в `wwwroot/images` | Ръчна проверка |
| DATA-04 | Поправен | Проверки за текст, цена и дати. `Price` е `decimal(10,2)` | `MovieFormModelTests` |
| DATA-05 | Поправен | Няма nullable предупреждения, `TreatWarningsAsErrors` е включен | Build |
| QA-01 | Поправен | Тестове, логове в сървисите, страници за грешки | CI |
| REPO-01 | Поправен | Генерираните файлове не са в репото | `.gitignore` |
| REPO-02 | Поправен | `wwwroot/wwwroot` е изтрита | Ръчна проверка |
| UI-01 | Поправен | Bootstrap 5.3.9 и класове от версия 5 | Ръчна проверка |
| UI-02 | Поправен | Bootstrap JavaScript се зарежда веднъж | Ръчна проверка |
| UI-03 | Поправен | `textarea` за дълъг текст, без заглавия в `p` | Ръчна проверка |
| STYLE-01 | Поправен | `ActorMovie`, `ActorsMovies`, параметър `id`. Таблицата запазва името си | `MigrationsTests` |

## Функционални дефекти

| ID | Приоритет | Място и доказателство | Проблем | Критерий за поправка |
| --- | --- | --- | --- | --- |
| BUG-01 | P1 | [ProducersService.cs](../src/CinemaTickets/Data/Services/ProducersService.cs), редове 24–28: `_db.Actors.FirstOrDefaultAsync(...)` и `_db.Actors.Remove(producer)` | Delete работи с актьори, вместо с продуценти. При съвпадащ Id се изтрива актьор. | Изтриването засяга само избрания продуцент; актьор със същото Id остава. |
| BUG-02 | P1 | [Program.cs](../src/CinemaTickets/Program.cs), 11–14; [MoviesController.cs](../src/CinemaTickets/Controllers/MoviesController.cs), 13–16 | Контролерът изисква IMoviesService, но няма регистрация за него. | Добавена регистрация `AddScoped<IMoviesService, MovieService>()`; контролерът се създава успешно. |
| BUG-03 | P1 | [ActorsService.cs](../src/CinemaTickets/Data/Services/ActorsService.cs), [ProducersService.cs](../src/CinemaTickets/Data/Services/ProducersService.cs), [CinemasService.cs](../src/CinemaTickets/Data/Services/CinemasService.cs), [MovieService.cs](../src/CinemaTickets/Data/Services/MovieService.cs), във всеки файл 39–43 | Update извиква SaveChangesAsync без await; завършването на метода не гарантира завършен запис. | Всеки Update изчаква записа и предава грешките към извикващия код. |
| BUG-04 | P1 | [ActorsController.cs](../src/CinemaTickets/Controllers/ActorsController.cs), [ProducersController.cs](../src/CinemaTickets/Controllers/ProducersController.cs), [CinemasController.cs](../src/CinemaTickets/Controllers/CinemasController.cs), във всеки файл 49–57 | POST Edit не изчаква `_service.Update(...)` и веднага пренасочва. | Edit връща Task<IActionResult> и изчаква Update преди пренасочване. |
| BUG-05 | P2 | Същите три контролера, редове 39, 45, 62; [Views](../src/CinemaTickets/Views/) | Използват `View("NotFound")`, но в архива няма NotFound.cshtml. | Несъществуващ Id връща HTTP 404 чрез NotFound() или подходящ изглед със статус 404. |
| BUG-06 | P2 | Четирите сървиса от BUG-03, редове 24–28 | След FirstOrDefaultAsync резултатът се подава към Remove без проверка за null. | Delete обработва липсващ запис предвидимо; контролерът връща 404 или друго изрично договорено поведение. |
| BUG-07 | P1 | [MoviesController.cs](../src/CinemaTickets/Controllers/MoviesController.cs), 43–46; [Views/Movies](../src/CinemaTickets/Views/Movies/) | Details няма проверка за null; папката съдържа само Index.cshtml и липсва Details.cshtml. | Съществуващ филм показва детайли; липсващ филм връща 404. |
| BUG-08 | P1 | [Movies/Index.cshtml](../src/CinemaTickets/Views/Movies/Index.cshtml), 18 и 57–60; [Controllers](../src/CinemaTickets/Controllers/) | Връзките сочат към Movies/Edit и Orders/AddItemToShoppingCart, но няма съответните действия/OrdersController. | Действията са реализирани или връзките са премахнати до реализацията им. |
| BUG-09 | P2 | [MoviesController.cs](../src/CinemaTickets/Controllers/MoviesController.cs), 25–38; [MovieService.cs](../src/CinemaTickets/Data/Services/MovieService.cs), 13–16 | Търсенето изисква пълно съвпадение чрез string.Equals и филтрира след ToListAsync. Това не изпълнява търсенето по част от текст, изисквано в условието. | Филтърът се прилага в заявката преди материализацията; част от заглавие/описание намира филма. |
| BUG-10 | P2 | [MovieService.cs](../src/CinemaTickets/Data/Services/MovieService.cs), 33–36 | GetById не зарежда изрично Cinema, Producer и Actors_Movies/Actor. | Детайлната заявка зарежда необходимите свързани данни, включително в нов DbContext. |

## Сигурност и входни данни

| ID | Приоритет | Място и доказателство | Проблем | Критерий за поправка |
| --- | --- | --- | --- | --- |
| SEC-01 | P1 | [ActorsController.cs](../src/CinemaTickets/Controllers/ActorsController.cs), [ProducersController.cs](../src/CinemaTickets/Controllers/ProducersController.cs), [CinemasController.cs](../src/CinemaTickets/Controllers/CinemasController.cs), POST действията на 26–34, 49–57, 65–70; [Program.cs](../src/CinemaTickets/Program.cs), 8 | Няма ValidateAntiForgeryToken на POST действията или глобално конфигуриран antiforgery validation filter. | Заявки за промяна без валиден antiforgery token се отхвърлят. |
| SEC-02 | P1 | [Program.cs](../src/CinemaTickets/Program.cs), 8–29; [ApplicationDbContext.cs](../src/CinemaTickets/Data/ApplicationDbContext.cs), 7; [ApplicationUser.cs](../src/CinemaTickets/Models/ApplicationUser.cs), 6–9 | Има IdentityDbContext, но няма регистрация на Identity и UseAuthentication. Контекстът не използва ApplicationUser като generic параметър; CRUD контролерите нямат ограничения за достъп. | Ако управлението изисква вход: Identity е свързан с ApplicationUser, middleware и права са настроени и неоторизираните промени се отказват. |
| SEC-03 | P1 | Трите POST Edit действия от BUG-04, редове 50–56; Update в четирите сървиса, 39–43 | Няма проверка за съвпадение между route id и model.Id. Update не използва параметъра Id, а подава целия модел към Update. | Несъвпадащи идентификатори се отхвърлят преди промяна. |
| ARCH-01 | P2 | Трите CRUD контролера, Create/Edit; [Actors/Create.cshtml](../src/CinemaTickets/Views/Actors/Create.cshtml), 1 | Формите приемат и показват entity модели директно. Bind ограничава част от входните полета, но няма отделни модели за тези форми. | Въвеждат се ViewModels/DTO за входа и изрично прехвърляне на разрешените полета. |

## Данни и поддръжка

| ID | Приоритет | Място и доказателство | Проблем / задача | Критерий за поправка |
| --- | --- | --- | --- | --- |
| DATA-01 | P2 | [ApplicationDbInitializer.cs](../src/CinemaTickets/Data/ApplicationDbInitializer.cs), 15; [Migrations](../src/CinemaTickets/Migrations/) | Стартирането използва EnsureCreated, а проектът съдържа EF миграции. Не е установено изпълнение на Migrate при старт. | Избран е един подход за схемата; при подход с миграции EnsureCreated се премахва и прилагането на миграциите се описва. |
| DATA-02 | P2 | [Program.cs](../src/CinemaTickets/Program.cs), 35; [ApplicationDbInitializer.cs](../src/CinemaTickets/Data/ApplicationDbInitializer.cs), 18, 56, 95, 134, 146–147, 214 | Seed се извиква във всяка среда; има проверки Any(), но връзките използват твърдо зададени Id. | Seed е ограничен до изрично избрани среди; връзките използват реално създадените/намерени обекти и повторният старт е безопасен. |
| DATA-03 | P2 | [ApplicationDbInitializer.cs](../src/CinemaTickets/Data/ApplicationDbInitializer.cs), напр. 25, 64, 103, 143 | Изображенията сочат към външни HTTP адреси. Текущата достъпност на адресите не е проверявана. | Използват се контролирани локални ресурси или проверени HTTPS адреси. |
| DATA-04 | P2 | [Movie.cs](../src/CinemaTickets/Models/Movie.cs), 12–18 | Няма изрични правила за задължителни текстови полета, допустима цена и EndDate > StartDate. | Невалидните стойности се отхвърлят с ясни съобщения. |
| DATA-05 | P2 | [cinemaTickets.csproj](../src/CinemaTickets/cinemaTickets.csproj), 5; [Actor_Movie.cs](../src/CinemaTickets/Models/Actor_Movie.cs), 6, 9; [ApplicationUser.cs](../src/CinemaTickets/Models/ApplicationUser.cs), 9; [Movie.cs](../src/CinemaTickets/Models/Movie.cs), 30; [Producer.cs](../src/CinemaTickets/Models/Producer.cs), 12, 17, 21 | Nullable е включен, но non-nullable свойства нямат инициализация. GetById също връща потенциален null чрез non-nullable Task<T>. | Nullable договорите съответстват на реалното поведение; компилацията се проверява за свързаните предупреждения. |
| ARCH-02 | P3 | [Data/Services](../src/CinemaTickets/Data/Services/); ActorsController, ProducersController, CinemasController | Четирите сървиса и трите CRUD контролера повтарят сходна структура. Архитектурна задача, не самостоятелна runtime грешка. | Общите правила се прилагат последователно; извлича се общ код само когато има полза. |
| ARCH-03 | P3 | [Actor.cs](../src/CinemaTickets/Models/Actor.cs), 8–22; [Producer.cs](../src/CinemaTickets/Models/Producer.cs), 8–21 | Има повторение на лични данни и валидации. Моделите не са идентични: Actor има Actors_Movies и различна nullable декларация. | Оценява се общ модел/компонент за повторението; наследяването не е задължително. |
| QA-01 | P2 | [HomeController.cs](../src/CinemaTickets/Controllers/HomeController.cs), 9–13, 26–29; [Program.cs](../src/CinemaTickets/Program.cs), 17–22; съдържанието на архива | В HomeController има инжектиран ILogger, но няма негови извиквания. В архива няма тестов проект. Има глобален UseExceptionHandler извън Development. | Добавят се тестове за основните дефекти и при нужда контекст към логовете; не се дублира безусловно съществуващата обработка на грешки. |

## Репозитори и интерфейс

| ID | Приоритет | Място и доказателство | Проблем / задача | Критерий за поправка |
| --- | --- | --- | --- | --- |
| REPO-01 | P3 | Съдържание на архива: cinemaTickets/.vs/, cinemaTickets/cinemaTickets/bin/, obj/, cinemaTickets.csproj.user | Включени са генерирани/локални файлове; в архива няма .gitignore, README или .git. Това не доказва състоянието на отделно GitHub repo. | Новото repo съдържа сорс, .gitignore и README; генерираните файлове не се проследяват. |
| REPO-02 | P3 | [wwwroot](../src/CinemaTickets/wwwroot/) и [wwwroot/wwwroot](../src/CinemaTickets/wwwroot/wwwroot/) | Дублирана папка със статични ресурси и различаващи се css/site.css. | Остава един активен набор ресурси след проверка кои файлове са нужни. |
| UI-01 | P3 | [bootstrap.css](../src/CinemaTickets/wwwroot/lib/bootstrap/dist/css/bootstrap.css), 3; [Movies/Index.cshtml](../src/CinemaTickets/Views/Movies/Index.cshtml), 18, 54; [Actors/Create.cshtml](../src/CinemaTickets/Views/Actors/Create.cshtml), 37 | Включен е Bootstrap v5.1.0, но изгледите използват float-right; в предоставения Bootstrap CSS този клас липсва. | Класовете се съобразяват с включения CSS, например float-end. Обновяване на версията е отделна проверка. |
| UI-02 | P2 | [_Layout.cshtml](../src/CinemaTickets/Views/Shared/_Layout.cshtml), 61–62 | Зареждат се и bootstrap.bundle.min.js, и bootstrap.min.js. | Остава едно зареждане на Bootstrap JavaScript. |
| UI-03 | P3 | [Actors/Create.cshtml](../src/CinemaTickets/Views/Actors/Create.cshtml), 9–11, 30–33; [Movies/Index.cshtml](../src/CinemaTickets/Views/Movies/Index.cshtml), 15–20 | Биографията е едноредов input; заглавия са поставени вътре в p. | Bio използва textarea; заглавията са извън p. |
| STYLE-01 | P3 | [Actor_Movie.cs](../src/CinemaTickets/Models/Actor_Movie.cs), 3; [ApplicationDbContext.cs](../src/CinemaTickets/Data/ApplicationDbContext.cs), 12; Delete/Update в сървисите | Имена Actor_Movie, Actors_Movies и параметър Id — задача за уеднаквяване на стила. | Приет е последователен стил; промени в EF именуването се проверяват и за влияние върху схемата. |

## Уточнения спрямо първоначалния списък

- **Create не губи await за Update.** В трите CRUD контролера Create извиква синхронния Add, който използва SaveChanges. Дефектът в контролерите е в Edit (BUG-04).
- **GetAll вече включва Cinema.** MovieService.cs:15 съдържа `.Include(x => x.Cinema)`. Липсата на Include е в GetById. Достъпът `item.Cinema.Name` в Movies/Index.cshtml:29 няма null проверка, но само това не доказва реално падане на Index с валидна база.
- **Глобален обработчик има.** Program.cs:19 съдържа UseExceptionHandler. „Няма логване“ не е доказано за рамката; установено е само липсата на собствени извиквания към ILogger в проверения код.
- **MovieService и IMoviesService могат да имат различни имена.** Реалният дефект е липсващата DI регистрация.
- **Actor и Producer не са напълно идентични**, а MoviesController не е пълен CRUD контролер като останалите три.
- **EnsureCreated и миграциите присъстват в един проект**, но архивът не доказва, че и двата подхода вече са изпълнени върху една и съща база.
