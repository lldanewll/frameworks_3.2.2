# Структура проекта

## Корневая директория

```
task2_framework/
├── README.md                    # Полная документация проекта
├── QUICKSTART.md                # Быстрый старт
├── SUMMARY.md                   # Итоговый отчет
└── csharp/                      # C# проект
```

## Исходный код (csharp/src/Pr2.ModulesAndDi/)

### Ядро системы (Core/)
```
Core/
├── IAppModule.cs                # Контракт модуля
├── IAppAction.cs                # Контракт действия
├── ModuleCatalog.cs             # Обнаружение и загрузка модулей
└── ModuleLoadException.cs       # Исключение для ошибок загрузки
```

### Модули (Modules/)
```
Modules/
├── CoreModule.cs                # Базовый модуль (Clock, Storage)
├── LoggingModule.cs             # Журналирование
├── ValidationModule.cs          # Валидация данных
├── ExportModule.cs              # Экспорт в файл
├── ReportModule.cs              # Формирование отчетов
└── LifetimeModule.cs            # Демонстрация времен жизни
```

### Сервисы (Services/)
```
Services/
├── IClock.cs                    # Интерфейс часов
├── SystemClock.cs               # Реализация часов
├── IStorage.cs                  # Интерфейс хранилища
├── InMemoryStorage.cs           # Хранилище в памяти
├── ILifetimeDemo.cs             # Интерфейс для демонстрации
├── SingletonService.cs          # Singleton сервис
└── TransientService.cs          # Transient сервис
```

### Главная программа и конфигурация
```
├── Program.cs                   # Точка входа
├── Pr2.ModulesAndDi.csproj      # Файл проекта
├── appsettings.json             # Основная конфигурация
├── appsettings.scenario1.json   # Сценарий 1
├── appsettings.scenario2.json   # Сценарий 2
├── appsettings.scenario3.json   # Сценарий 3
├── appsettings.error-missing.json      # Ошибка: отсутствующий модуль
└── appsettings.error-dependency.json   # Ошибка: отсутствующая зависимость
```

## Тесты (csharp/tests/Pr2.ModulesAndDi.Tests/)

```
tests/Pr2.ModulesAndDi.Tests/
├── ModuleCatalogTests.cs        # Тесты каталога модулей
└── Pr2.ModulesAndDi.Tests.csproj
```

## Скрипты демонстрации (csharp/)

```
csharp/
├── run-scenarios.ps1            # Скрипт для Windows
└── run-scenarios.sh             # Скрипт для Linux/macOS
```

## Статистика

- **Всего файлов:** 31
- **C# файлов:** 23
- **Конфигураций:** 6
- **Модулей:** 6
- **Тестов:** 4
- **Документов:** 3

## Ключевые файлы для проверки

1. **Core/ModuleCatalog.cs** - логика обнаружения и загрузки модулей
2. **Program.cs** - главная программа, демонстрирует использование ядра
3. **Modules/*.cs** - реализация модулей
4. **tests/ModuleCatalogTests.cs** - все тесты
5. **README.md** - полная документация

## Запуск

```bash
cd csharp
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj
```

## Демонстрация

```bash
cd csharp
.\run-scenarios.ps1    # Windows
./run-scenarios.sh     # Linux/macOS
```

## Тестирование

```bash
cd csharp
dotnet test
```
