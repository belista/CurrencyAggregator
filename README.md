# CurrencyAggregator

Микросервисная система для агрегации курсов валют с сайта Центрального банка РФ и предоставления пользователям персонализированного списка отслеживаемых валют.

## Архитектура и состав решения

Решение построено с использованием принципов **Clean Architecture** и паттерна **CQRS (MediatR)** и состоит из следующих сервисов:

* **`CurrencyAggregator.Persistence`** — общий слой доступа к данным (EF Core, PostgreSQL, сущности и миграции).
* **`CurrencyAggregator.MigrationService`** — консольный сервис автоматического применения миграций БД при развертывании (с механизмом Retry при ожидании готовности БД).
* **`CurrencyAggregator.CurrencyWorker`** — фоновый сервис (`BackgroundService` + `PeriodicTimer`), регулярно загружающий актуальные курсы валют с сайта ЦБ РФ (с учетом кодировки `windows-1251` и номинала валют).
* **`CurrencyAggregator.UserService`** (`Domain`, `Application`, `Infrastructure`, `Api`) — микросервис управления пользователями (регистрация, вход, выход с отзывом JWT-токена по `jti` в общий кэш Redis).
* **`CurrencyAggregator.FinanceService`** (`Domain`, `Application`, `Infrastructure`, `Api`) — микросервис получения курсов валют для авторизованного пользователя и управления списком избранного.
* **`CurrencyAggregator.ApiGateway`** — единая точка входа на базе **YARP (Yet Another Reverse Proxy)** с проверкой подписи JWT, валидацией отозванных токенов через **Redis** и агрегированным Swagger UI.
* **`CurrencyAggregator.UserService.Tests` / `FinanceService.Tests`** — модульные тесты (`xUnit` + `NSubstitute`) для обработчиков команд и запросов.

### Схема базы данных (PostgreSQL)

* **`currency`** (`id`, `name`, `rate`) — справочник валют и их актуальный курс к рублю за 1 единицу.
* **`users`** (`id`, `name`, `password`) — зарегистрированные пользователи (пароли хранятся в виде BCrypt-хэшей).
* **`user_favorite_currencies`** (`user_id`, `currency_id`) — связь «многие-ко-многим» для избранных валют пользователя.

---

## Технологический стек

* **.NET 10 / C#** (ASP.NET Core Web API, Worker Service)
* **PostgreSQL 16** + **Entity Framework Core** (`Npgsql`)
* **Redis 7** (`StackExchangeRedis`) — распределённый чёрный список отозванных JWT-токенов
* **MediatR** + **FluentValidation** (CQRS и валидация)
* **JWT Bearer Authentication** + **BCrypt.Net**
* **YARP (Yet Another Reverse Proxy)**
* **Swagger / OpenAPI (Swashbuckle)**
* **xUnit** + **NSubstitute**
* **Docker** & **Docker Compose**

---

## Быстрый запуск (Docker Compose)

1. Убедитесь, что у вас установлен и запущен **Docker Desktop**.
2. В корне репозитория выполните команду:
   ```bash
   docker compose up --build
   ```
3. Порядок автоматического запуска:
   * Поднимаются контейнеры **PostgreSQL** (`postgres`) и **Redis** (`redis`).
   * **MigrationService** применяет миграции к БД и завершается с кодом `0`.
   * Запускаются **CurrencyWorker** (сразу выполняет первичную загрузку курсов ЦБ РФ), **UserService**, **FinanceService** и **ApiGateway**.

Внутренние микросервисы изолированы внутри сети Docker. Единственная открытая точка входа — **`http://localhost:5000`**.

---

## Локальный запуск (без Docker)

1. Запустите локальные экземпляры **PostgreSQL** (`localhost:5432`) и **Redis** (`localhost:6379`) и проверьте строки подключения в `appsettings.json` проектов.
2. Примените миграции:
   ```bash
   dotnet run --project CurrencyAggregator.MigrationService
   ```
3. Запустите одновременно 4 проекта (`Multiple startup projects` в IDE):
   * `CurrencyAggregator.CurrencyWorker`
   * `CurrencyAggregator.UserService.Api` (порт `5001`)
   * `CurrencyAggregator.FinanceService.Api` (порт `5002`)
   * `CurrencyAggregator.ApiGateway` (порт `5000`)

---

## Проверка API через Swagger UI

Откройте агрегированный Swagger на уровне API Gateway:
**`http://localhost:5000/swagger`**

1. В правом верхнем углу в выпадающем списке **Select a definition** выберите **User Service API**:
   * Выполните `POST /api/Auth/register` (укажите `name` и `password`) и скопируйте полученный JWT `token`.
2. Переключите определение в правом верхнем углу на **Finance Service API**:
   * Нажмите кнопку **Authorize** и вставьте скопированный токен.
   * Вызовите `GET /api/Currencies/all`, чтобы посмотреть список загруженных валют и их `id`.
   * Вызовите `POST /api/Currencies/favorites/{currencyId}`, чтобы добавить интересующие валюты в избранное.
   * Вызовите `GET /api/Currencies/my` — сервис вернет актуальные курсы **только** избранных валют текущего пользователя.
3. Вернитесь в **User Service API** и вызовите `POST /api/Auth/logout` — `jti` токена попадёт в Redis, и при повторном запросе к `Finance Service API` шлюз мгновенно вернёт `401 Unauthorized`.

---

## Запуск Unit-тестов

```bash
dotnet test
```
