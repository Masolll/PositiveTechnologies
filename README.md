# 🔧 Support Tickets API

REST API для управления обращениями в службу поддержки. Приложение позволяет создавать, получать, обновлять и удалять обращения, отслеживать их состояние и взаимодействовать с внешними сервисами.

Проект разработан в рамках тестового задания на стажерскую программу **Positive Technologies**.

## 🛠 Технологический стек

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- SignalR
- xUnit, Moq
- Swagger / OpenAPI

## ⭐ Реализованный функционал

### Управление обращениями

Реализованы CRUD-операции: создание, чтение, обновление (PUT) и удаление обращений.

### Пагинация

Получение списка обращений поддерживает пагинацию. Ответ содержит элементы текущей страницы и общее количество записей.

### Валидация входных данных

Используются Data Annotations и пользовательские валидаторы. Проверяются обязательные поля, диапазоны числовых значений, email, перечисления, IP-адреса, коллекции и словари метаданных.

### Уведомления через SignalR

Клиенты получают уведомления после успешного создания, обновления или удаления обращения.

### Экспорт данных

Реализована интеграция с внешним API для экспорта обращений. В решение входит проект `ExternalServiceMock`, имитирующий внешний сервис.

### Обработка ошибок

Ошибки при выполнении операций API и взаимодействии с внешним сервисом обрабатываются с возвратом соответствующих HTTP-статусов и сообщений.

## 🗄 Модель данных

Основная сущность приложения — `SupportTicket`, содержащая 20 свойств различных типов.

### Поля сущности SupportTicket

| Поле | Тип данных | Описание |
|---|---|---|
| `Id` | `Guid` | Уникальный идентификатор |
| `Priority` | `byte` | Приоритет обращения (1–5) |
| `EstimatedCost` | `decimal` | Предполагаемая стоимость |
| `Rating` | `double?` | Оценка (1–5) |
| `ExternalCode` | `long` | Внешний код обращения |
| `AttachmentCount` | `int` | Количество вложений |
| `Description` | `string` | Описание обращения |
| `ContactEmail` | `string?` | Email контактного лица |
| `CreatedAt` | `DateTimeOffset` | Дата и время создания записи в БД|
| `EstimatedDuration` | `TimeSpan?` | Предполагаемая длительность |
| `StartDate` | `DateTime?` | Дата начала работ |
| `PlannedDate` | `DateOnly?` | Планируемая дата завершения |
| `IsActive` | `bool` | Признак активности |
| `Status` | `TicketStatus` | Текущий статус |
| `Category` | `TicketCategory` | Категория обращения |
| `Tags` | `List<string>` | Список тегов |
| `AttachmentIds` | `List<Guid>` | Идентификаторы вложений |
| `Metadata` | `Dictionary<string, string>` | Дополнительные метаданные |
| `AllowedIpAddresses` | `string[]` | Допустимые IP-адреса |
| `DivisionCode` | `char` | Код подразделения |

## 📁 Архитектура и структура проекта

Решение состоит из трех проектов:

- **TestTask** — REST API, бизнес-логика и работа с базой данных.
- **ExternalServiceMock** — имитация внешнего сервиса экспорта.
- **Tests** — автоматизированные тесты.

### Структура решения

```text
.
├── ExternalServiceMock
│   ├── Controllers/
│   ├── appsettings.json
│   └── Program.cs
│
├── TestTask
│   ├── Contracts/
│   ├── Controllers/
│   ├── Data/
│   ├── Hubs/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   ├── appsettings.json
│   └── Program.cs
│
├── Tests
│   ├── Contracts/
│   ├── Helpers/
│   ├── Repositories/
│   ├── Services/
│   ├── appsettings.json
│   └── Tests.csproj
│
├── .gitignore
└── TestTask.slnx
```

## 🚀 Запуск проекта

### Необходимые инструменты

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL
- Git

### 1. Клонирование репозитория

```bash
git clone https://github.com/Masolll/PositiveTechnologies.git
cd PositiveTechnologies
```

### 2. Настройка PostgreSQL

Создайте базу данных PostgreSQL для приложения.

В файле `TestTask/appsettings.json` укажите строку подключения:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=your_db_name;Username=postgres;Password=your_password"
  }
}
```

Для проекта `Tests` также необходимо указать строку подключения в `Tests/appsettings.json`.

**Рекомендуется использовать отдельную базу данных для тестов**, чтобы тестовые операции не затрагивали данные приложения.

### 3. Настройка внешнего сервиса

В файле `TestTask/appsettings.json` укажите адрес внешнего сервиса экспорта:

```json
{
  "ExternalService": {
    "ImportUrl": "http://localhost:<mock-port>/api/tickets/import"
  }
}
```

Если используется `ExternalServiceMock`, порт следует взять из вывода запуска этого проекта.

### 4. Восстановление зависимостей

Из корневой директории решения выполните:

```bash
dotnet restore TestTask.slnx
```

### 5. Применение миграций

Установите инструменты Entity Framework Core CLI версии 8:

```bash
dotnet tool install --global dotnet-ef --version 8.0.0
```

Если инструмент уже установлен, этот шаг можно пропустить.

Примените существующие миграции к базе данных:

```bash
dotnet ef database update --project TestTask/TestTask.csproj --startup-project TestTask/TestTask.csproj
```

Команда создаст необходимые таблицы в базе данных, указанной в конфигурации `TestTask`.

### 6. Запуск внешнего сервиса

В отдельном терминале из корневой директории решения выполните:

```bash
dotnet run --project ExternalServiceMock/ExternalServiceMock.csproj
```

Убедитесь, что сервис запущен, и используйте его адрес в параметре `ExternalService:ImportUrl`.

### 7. Запуск API

В другом терминале выполните:

```bash
dotnet run --project TestTask/TestTask.csproj
```

После запуска API будет доступно по адресу, указанному в выводе терминала.

### 8. Swagger

Документация API доступна через Swagger UI:

```text
https://localhost:<port>/swagger
```

Порт зависит от конфигурации запуска приложения.

## 🧪 Тестирование

Для автоматизированного тестирования используются xUnit, Moq и Entity Framework Core.

| Компонент | Тип тестирования | Проверяемая функциональность |
|---|---|---|
| `TicketRepository` | Интеграционные тесты | CRUD-операции и пагинация |
| `TicketService` | Unit-тесты | Бизнес-логика, взаимодействие с репозиторием и уведомления |
| `CreateTicketRequest` | Тесты валидации | Проверка входных данных при создании |
| `UpdateTicketRequest` | Тесты валидации | Проверка входных данных при обновлении |

Для запуска тестов из корневой директории решения выполните:

```bash
dotnet test Tests/Tests.csproj
```

## 🏁 Итог

✔ Реализованы функциональные и нефункциональные требования тестового задания.
