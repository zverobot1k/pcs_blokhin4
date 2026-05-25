# 📚 Документация TourGuide - Индекс

Полный индекс всей документации проекта.

---

## 🎯 С чего начать?

### Первый запуск
1. 📖 [QUICK_START.md](QUICK_START.md) - За 5 минут до запуска
2. 📋 [README.md](README.md) - Основная информация о проекте

### Глубокое изучение
3. 🏗️ [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md) - Структура файлов
4. 📝 [IMPLEMENTATION_GUIDE.md](IMPLEMENTATION_GUIDE.md) - Как всё реализовано
5. 🚀 [DEPLOYMENT.md](DEPLOYMENT.md) - Развертывание на разные платформы

### Дополнительно
6. 🔌 [API_INTEGRATION_GUIDE.md](API_INTEGRATION_GUIDE.md) - Интеграция с REST API
7. 📋 [CHANGELOG.md](CHANGELOG.md) - История обновлений

---

## 📖 Документы по категориям

### Введение и настройка

| Документ | Описание | Аудитория |
|----------|---------|----------|
| [QUICK_START.md](QUICK_START.md) | Быстрый старт за 5 минут | Все |
| [README.md](README.md) | Полная документация проекта | Все |
| [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md) | Описание структуры файлов | Разработчики |

### Разработка

| Документ | Описание | Аудитория |
|----------|---------|----------|
| [IMPLEMENTATION_GUIDE.md](IMPLEMENTATION_GUIDE.md) | Как реализован каждый функционал | Разработчики |
| [API_INTEGRATION_GUIDE.md](API_INTEGRATION_GUIDE.md) | Интеграция с REST API | Разработчики, Backend |
| [DEPLOYMENT.md](DEPLOYMENT.md) | Сборка и развертывание | DevOps, Разработчики |

### История и журналы

| Документ | Описание | Аудитория |
|----------|---------|----------|
| [CHANGELOG.md](CHANGELOG.md) | История обновлений | Все |

---

## 🔍 Поиск по темам

### EntityFramework & БД
- 📖 [README.md - 🗄️ Модели Данных](README.md#-модели-данных)
- 🏗️ [PROJECT_STRUCTURE.md - 🗄️ Инициализация БД](PROJECT_STRUCTURE.md#-инициализация-бд)
- 📝 [IMPLEMENTATION_GUIDE.md - 7. Модели данных](IMPLEMENTATION_GUIDE.md#7-модели-данных-)
- 📝 [IMPLEMENTATION_GUIDE.md - Слой данных](IMPLEMENTATION_GUIDE.md#7-слой-данных-entity-framework--postgresql-)

### MVVM & ViewModels
- 📖 [README.md - Архитектура](README.md#-архитектура)
- 📝 [IMPLEMENTATION_GUIDE.md - 5. Модели данных](IMPLEMENTATION_GUIDE.md#5-модели-данных-)
- 🏗️ [PROJECT_STRUCTURE.md - ViewModels](PROJECT_STRUCTURE.md#-основные-классы-и-интерфейсы)

### UI & XAML
- 📝 [IMPLEMENTATION_GUIDE.md - Pages & Views](IMPLEMENTATION_GUIDE.md#-views-xaml-pages)
- 🏗️ [PROJECT_STRUCTURE.md - Views (XAML Pages)](PROJECT_STRUCTURE.md#-views-xaml-pages)

### Навигация & маршруты
- 📝 [IMPLEMENTATION_GUIDE.md - Navigation](IMPLEMENTATION_GUIDE.md#navigation)
- 🏗️ [PROJECT_STRUCTURE.md - AppShell](PROJECT_STRUCTURE.md#-точки-входа-приложения)

### PostgreSQL & подключение
- 📋 [QUICK_START.md - Инициализация БД](QUICK_START.md#шаг-2-инициализация-бд)
- 📖 [README.md - Установка PostgreSQL](README.md#-установка-postgresql)
- 📝 [IMPLEMENTATION_GUIDE.md - DbContext](IMPLEMENTATION_GUIDE.md#-dbcontext-tourguidedbcontextcs)

### Решение проблем
- 📋 [QUICK_START.md - 🐛 Решение проблем](QUICK_START.md#-решение-проблем)
- 📖 [README.md - Особые требования](README.md#-особые-требования)
- 🚀 [DEPLOYMENT.md - 🐛 Отладка](DEPLOYMENT.md#-отладка)

### Развертывание
- 🚀 [DEPLOYMENT.md](DEPLOYMENT.md) - Полное руководство развертывания
- 📋 [QUICK_START.md - Запуск приложения](QUICK_START.md#шаг-4-запуск-приложения)

### REST API & Backend
- 🔌 [API_INTEGRATION_GUIDE.md](API_INTEGRATION_GUIDE.md) - Полное руководство интеграции

---

## 📚 Файлы проекта по типам

### Основные компоненты

**Models** (Модели данных)
- 📄 [Models/City.cs](Models/City.cs)
- 📄 [Models/Attraction.cs](Models/Attraction.cs)

**Views** (Пользовательский интерфейс)
- 📄 [Views/CitiesPage.xaml](Views/CitiesPage.xaml)
- 📄 [Views/CityDetailPage.xaml](Views/CityDetailPage.xaml)
- 📄 [Views/AttractionDetailPage.xaml](Views/AttractionDetailPage.xaml)

**ViewModels** (Логика представления)
- 📄 [ViewModels/CitiesViewModel.cs](ViewModels/CitiesViewModel.cs)
- 📄 [ViewModels/CityDetailViewModel.cs](ViewModels/CityDetailViewModel.cs)
- 📄 [ViewModels/AttractionDetailViewModel.cs](ViewModels/AttractionDetailViewModel.cs)

**Services** (Бизнес-логика)
- 📄 [Services/CityService.cs](Services/CityService.cs)
- 📄 [Services/AttractionService.cs](Services/AttractionService.cs)

**Data** (Слой доступа к БД)
- 📄 [Data/TourGuideDbContext.cs](Data/TourGuideDbContext.cs)

**Converters** (Конвертеры)
- 📄 [Converters/ValueConverters.cs](Converters/ValueConverters.cs)

**Конфигурация**
- 📄 [MauiProgram.cs](MauiProgram.cs)
- 📄 [Program.cs](Program.cs)
- 📄 [App.xaml](App.xaml)
- 📄 [AppShell.xaml](AppShell.xaml)
- 📄 [TourGuide.csproj](TourGuide.csproj)
- 📄 [appsettings.json](appsettings.json)

---

## 🔗 Внешние ресурсы

### Официальная документация
- [.NET MAUI Docs](https://learn.microsoft.com/en-us/dotnet/maui/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Community Toolkit MVVM](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)

### Обучающие материалы
- [MAUI Tutorial: Build Your First App](https://learn.microsoft.com/en-us/dotnet/maui/get-started/first-app)
- [EF Core Getting Started](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app)
- [XAML Fundamentals](https://learn.microsoft.com/en-us/dotnet/maui/xaml/fundamentals/markup-expressions)

### Сообщество
- [GitHub Issues](https://github.com/issues)
- [Stack Overflow - maui tag](https://stackoverflow.com/questions/tagged/maui)
- [Microsoft Learn](https://learn.microsoft.com/)

---

## 🚀 Быстрые ссылки

| Действие | Ссылка |
|---------|--------|
| Начать разработку | [QUICK_START.md](QUICK_START.md) |
| Развернуть приложение | [DEPLOYMENT.md](DEPLOYMENT.md) |
| Понять архитектуру | [IMPLEMENTATION_GUIDE.md](IMPLEMENTATION_GUIDE.md) |
| Посмотреть структуру | [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md) |
| Интегрировать API | [API_INTEGRATION_GUIDE.md](API_INTEGRATION_GUIDE.md) |
| История обновлений | [CHANGELOG.md](CHANGELOG.md) |

---

## 💡 Советы

### Для новичков
1. Начните с [QUICK_START.md](QUICK_START.md)
2. Запустите приложение
3. Исследуйте код в [Views](Views/) и [ViewModels](ViewModels/)
4. Читайте [IMPLEMENTATION_GUIDE.md](IMPLEMENTATION_GUIDE.md)

### Для опытных разработчиков
1. Посмотрите [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md)
2. Изучите [API_INTEGRATION_GUIDE.md](API_INTEGRATION_GUIDE.md)
3. Проверьте [DEPLOYMENT.md](DEPLOYMENT.md) для CI/CD
4. Прочитайте [IMPLEMENTATION_GUIDE.md](IMPLEMENTATION_GUIDE.md#-архитектура)

### Для DevOps
1. Начните с [DEPLOYMENT.md](DEPLOYMENT.md)
2. Используйте GitHub Actions примеры
3. Настройте Code Signing
4. Сконфигурируйте релиз pipeline

---

## 📞 Контакты и поддержка

- 🐛 **Сообщить об ошибке**: Откройте Issue
- 💬 **Обсудить идею**: Создайте Discussion
- 📧 **Связаться**: [email protected]

---

## 📊 Статистика проекта

| Метрика | Значение |
|---------|----------|
| C# файлов | 20+ |
| XAML файлов | 6 |
| Строк кода | 2000+ |
| Документация | 6000+ слов |
| Поддерживаемые платформы | 4 (iOS, Android, macOS, Windows) |
| Версия | 1.0.0 |

---

**Последнее обновление**: 2024-05-18  
**Версия документации**: 1.0.0  
**Лицензия**: MIT License
