# EventTracker

Данный проект предназначен для управления мероприятиями и реализовано на основе ASP.NET Core Web API.

В рамках решения `EventTracker` проект `EventTrackerService` предоставляет REST API для создания, просмотра, обновления и удаления мероприятий.

## Инструкция для сборки и запуска

Для сборки решения `EventTracker` выполните в текущей директории

```
dotnet build
```

Для запуска проекта `EventTrackerService` выполните в текущей директории

```
dotnet run --project ./Src/EventTrackerService/EventTrackerService.csproj
```

Для сборки и запуска проекта рекомендуется открыть и запусить `EventTracker` решение из IDE.

## Краткая документация API

После запуска с предоставляемыми возможностями можно ознакомиться, исппользуя [Swagger](https://localhost:7087/swagger/index.html).

В рамках версия API 1.0 реализована конечные точки для выполнения CRUD операций с Event - меровриятиями.

- Event
  - Get: [/api/v1/event](https://localhost:7087/api/v1/event)
	- Возвращает все мероприятия.
  - Get: `/api/v1/event/{id}`
	- Возвращает одно мероприятие.
  - Post: `/api/v1/event`
	- Создаёт новое мероприятие.
  - Put: `/api/v1/event`
	- Полностью обновляет сведения о мероприятии.
  - Delete: `/api/v1/event/{id}`
	- Отменяет мероприятие.
