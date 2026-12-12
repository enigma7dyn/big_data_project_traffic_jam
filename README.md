# Traffic Jam Data Collector

`TrafficFetcherWorker` — фоновый сервис .NET для сбора данных о загруженности дорог TomTom Traffic API и сохранения результатов для анализа данных о пробках.

## Возможности

- Проверяет доступность интернета перед каждой загрузкой.
- Запускает сбор данных сразу после старта.
- Повторяет сбор каждые 5 минут.
- Загружает векторные тайлы TomTom для заданного набора координат на уровне zoom 12.
- Сохраняет данные в формате NDJSON в папке `TrafficData` на рабочем столе.
- Использует Human-readable JSON в каждой строке файла.

## Формат данных

Каждая строка файла имеет формат JSON:

```json
{
  "fetchedTime": "2026-01-01T12:00:00+06:00",
  "zoom": 12,
  "x": 2860,
  "y": 1368,
  "data": {}
}
```

Файлы создаются отдельно для каждой даты:

```text
TrafficData/
└── 2026-01-01.ndjson
```

## Требования

- .NET SDK 11.0 или новее
- Ключ API TomTom
- Доступ к `api.tomtom.com` и `www.google.com`

## Настройка

Не храните ключ API в репозитории. Для локального запуска используйте .NET User Secrets:

```powershell
dotnet user-secrets init
dotnet user-secrets set "TomTom:BaseUrl" "https://api.tomtom.com/"
dotnet user-secrets set "TomTom:ApiVersion" "2"
dotnet user-secrets set "TomTom:ApiKey" "ВАШ_API_KEY"
```

Затем запустите сервис:

```powershell
dotnet restore
dotnet run
```

Для остановки нажмите `Ctrl+C`.

## Основные настройки сбора

Настройки тайлов находятся в `Worker.cs`:

- Zoom: `12`
- Диапазон X: `2859-2862`
- Диапазон Y: `1366-1370`
- Интервал: каждые 5 минут

Для изменения территории или периодичности измените соответствующие константы и Cron-выражение в `Worker.cs`.

## Структура проекта

```text
TrafficFetcherWorker/
├── BLL/
│   ├── Internet/           # Проверка интернет-соединения
│   └── TomTom/             # Клиент и настройки TomTom API
├── Properties/
├── Program.cs              # Регистрация зависимостей и запуск Worker
├── Worker.cs               # Планировщик и сохранение тайлов
├── appsettings.json
└── TrafficFetcherWorker.csproj
```

## Git

Репозиторий проекта: https://github.com/Flutter007/big_data_project_traffic_jam
