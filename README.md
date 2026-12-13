# EventTracker

Проект предназначен для управления мероприятиями и реализован на основе .NET 11 и ASP.NET Core Web API.

В рамках решения `EventTracker` проект `EventTrackerService` предоставляет REST API для создания, просмотра, обновления и удаления мероприятий.

## Требования к окружению и зависимости

- Для сборки решения
  - .NET 11 SDK

- Для использования Swagger
  - Проект `EventTrackerService` необходимо запускать в Development окружении

## Инструкция для сборки и запуска

Перед сборкой решения убедитесь, что установлено .NET 11 SDK.

Для сборки решения `EventTracker` выполните в текущей директории команду

```
dotnet build
```

Для запуска проекта `EventTrackerService` выполните в текущей директории

```
dotnet run --project ./Src/EventTrackerService/EventTrackerService.csproj
```

Для сборки и запуска рекомендуется открыть `EventTracker` решение и запусить проект `EventTrackerService` из IDE.

## Краткая документация API и предоствляемых возможностей

В `EventTrackerService` проекте настроено и используется версионирование API. По умолчанию используется 1.0 версия API. Нужную версию API необходимо указывать в заголовке `X-API-Version` запроса.

- API 1.0
  - Возможности
    - Реализованы конечные точки для выполнения CRUD операций с Event - мероприятиями.
  - Events
    - Get: `/events`
      - Возвращает все мероприятия.
    - Get: `/events/{id}`
      - Возвращает одно мероприятие.
    - Post: `/events`
      - Создаёт новое мероприятие.
    - Put: `/events/{id}`
      - Полностью обновляет сведения о мероприятии.
    - Delete: `/events/{id}`
      - Отменяет мероприятие.

## Знакомство с возможностями и проверка API

С предоставляемыми возможностями можно ознакомиться, исппользуя Swagger или EventTrackerService.http - для проверки выполнения CRUD сценария в Visual Studio.

Запуск и использование Swagger доступны только в Development окружении.

Чтобы запустить Swagger

1. Выполните сборку решения

  ```
  dotnet build --configuration Debug
  ```

2. Запустите проект `EventTrackerService` с http профилем запуска (Development окружение с использованием http протокола) из текущей директории

  ```
  dotnet run --project ./Src/EventTrackerService/EventTrackerService.csproj --launch-profile http
  ```

3. Откройте страницу [Swagger](http://localhost:5047/swagger/index.html)
