# Deprecate

Небольшая консольная утилита на C# (.NET 11) для учёта устаревших/заброшенных проектов по путям в локальном списке `.deprecatedList`.

## Возможности

- Добавление пути проекта в список устаревших (`add`)
- Удаление пути проекта из списка (`remove`)
- Вывод всех сохранённых проектов и их количества (`list`)
- Проверка, отмечен ли конкретный путь как устаревший (`find`)

## Сборка и запуск

```bash
# Сборка проекта
dotnet build .\Deprecate.csproj -c Release

# Публикация под win-x64 без включения рантайма
dotnet publish .\Deprecate.csproj -c Release -r win-x64 --self-contained false
```

## Использование

```text
Deprecate <add|remove|list|find> [path]
```

Примеры:

```powershell
.\Deprecate.exe add "C:\Projects\OldApp"
.\Deprecate.exe find "C:\Projects\OldApp"
.\Deprecate.exe list
.\Deprecate.exe remove "C:\Projects\OldApp"
```

## Хранилище данных

Список путей хранится в файле `.deprecatedList` рядом с исполняемым файлом (`AppContext.BaseDirectory`), в кодировке UTF-8, по одному пути на строку.

## Структура кода

- `Program.cs` — разбор аргументов командной строки и маршрутизация команд `add`, `remove`, `list`, `find`.
- `FileManager.cs` — статический класс для работы с `.deprecatedList` (`Initialize`, `DeprecateProject`, `UndeprecateProject`, `ListDeprecatedProjects`, `FindDeprecatedProject`).

## Текущие ограничения

- `FileManager.Initialize()` объявлен, но не вызывается из `Program.cs`.
- `UndeprecateProject` удаляет совпадение через `string.Replace(path, string.Empty)`, из-за чего могут оставаться пустые строки или задеваться похожие подстроки путей.
- `DeprecateProject`, `UndeprecateProject` и `FindDeprecatedProject` проверяют существование пути на диске через `Path.Exists(path)`, поэтому удалить из списка уже стёртую папку не получится.
