# 🚀 Development & Deployment Guide

Полное руководство по отладке и развертыванию приложения TourGuide на разные платформы.

---

## 🔧 Разработка (Development)

### Предварительные требования

```bash
# Проверить версии
dotnet --version          # 8.0+
dotnet workload list      # MAUI должен быть в списке

# Если MAUI не установлен, установить
dotnet workload install maui

# Убедиться что PostgreSQL запущен
psql --version
sudo systemctl status postgresql  # Linux
brew services list        # macOS
```

### Рабочий цикл разработки

```bash
# 1. Клонирование и восстановление
git clone <repo-url>
cd TourGuide
dotnet restore

# 2. Инициализация БД
./setup-postgres.sh        # macOS/Linux
# Или вручную в Windows

# 3. Разработка
dotnet build -f net8.0-maccatalyst
dotnet run -f net8.0-maccatalyst

# 4. Отладка
# Откройте проект в Visual Studio 2022
# Установите breakpoints
# Нажмите F5 для отладки
```

### Основные команды разработки

```bash
# Пересборка проекта
dotnet clean && dotnet build

# Запуск с конкретной платформой
dotnet run -f <target_framework>

# Запуск с выводом детальных логов
dotnet run -f net8.0-maccatalyst --verbosity detailed

# Проверка ошибок кода
dotnet build --no-restore /p:EnforceCodeStyleInBuild=true

# Форматирование кода
dotnet format

# Запуск тестов (если есть)
dotnet test
```

---

## 🏗️ Сборка (Build)

### macOS (Mac Catalyst)

```bash
# Разработка (Debug)
dotnet build -f net8.0-maccatalyst -c Debug

# Выпуск (Release)
dotnet build -f net8.0-maccatalyst -c Release

# Создание .app пакета
dotnet build -f net8.0-maccatalyst -c Release /p:BuildAppBundle=true
```

**Результат**: `bin/Release/net8.0-maccatalyst/TourGuide.app`

### iOS (на macOS)

```bash
# Разработка (Debug) для симулятора
dotnet build -f net8.0-ios -c Debug /p:TargetFramework=net8.0-ios

# Выпуск дляDevice
dotnet build -f net8.0-ios -c Release /p:TargetFramework=net8.0-ios /p:RuntimeIdentifier=ios-arm64

# Запуск в симуляторе
dotnet build -f net8.0-ios -c Debug /p:TargetFramework=net8.0-ios -t Run
```

### Android

```bash
# Разработка (Debug)
dotnet build -f net8.0-android -c Debug

# Выпуск (Release) - создает .aab для Google Play
dotnet build -f net8.0-android -c Release /p:AndroidPackageFormat=aab

# или APK для инсталляции на устройство
dotnet build -f net8.0-android -c Release /p:AndroidPackageFormat=apk

# Установка на подключённое устройство
dotnet build -f net8.0-android -c Debug -t Install
```

### Windows (WinUI)

```bash
# Разработка (Debug)
dotnet build -f net8.0-windows10.0.19041.0 -c Debug

# Выпуск (Release)
dotnet build -f net8.0-windows10.0.19041.0 -c Release

# Запуск
dotnet run -f net8.0-windows10.0.19041.0
```

---

## 📦 Упаковка для распределения

### macOS App Bundle

```bash
# Создание подписанного app bundle
dotnet build -f net8.0-maccatalyst -c Release \
  /p:BuildAppBundle=true \
  /p:CodeSigningKey="Apple Development" \
  /p:ProvisioningProfile="MyProfile"

# Результат: bin/Release/net8.0-maccatalyst/TourGuide.app
```

### iOS Distribution

```bash
# Создание IPA файла для TestFlight/App Store
dotnet publish -f net8.0-ios -c Release \
  /p:ApplicationVersion=1 \
  /p:ApplicationDisplayVersion="1.0.0" \
  /p:ProvisioningProfile="MyDistributionProfile" \
  /p:CodeSigningKey="iPhone Distribution"

# Результат: bin/Release/net8.0-ios/*/TourGuide.ipa
```

### Android Distribution

```bash
# Подпись AAB файла для Google Play
jarsigner -verbose -sigalg SHA1withRSA -digestalg SHA1 \
  -keystore keystore.jks \
  bin/Release/net8.0-android/TourGuide.aab alias_name

# Загруженить в Google Play Console
```

### Windows Distribution

```bash
# Создание MSIX пакета для Microsoft Store
dotnet publish -f net8.0-windows10.0.19041.0 -c Release \
  /p:MsixPackageType=msix \
  /p:GenerateAppxPackageOnBuild=true
```

---

## 🐛 Отладка

### Логирование

```csharp
// В любом сервисе или ViewModel
Debug.WriteLine($"Загружено {cities.Count} городов");

// Или использовать систему логирования
ILogger<CitiesViewModel> logger;
logger.LogInformation($"Загружено {cities.Count} городов");
```

### Общие ошибки и решения

#### 1. "Could not find a part of the path"
```
Причина: Неправильно указана строка подключения или БД не создана
Решение:
1. Проверьте TourGuideDbContext.cs
2. Убедитесь что PostgreSQL запущен
3. Выполните ./setup-postgres.sh
```

#### 2. "System.InvalidOperationException: DbContext not initialized"
```
Причина: DbContext не зарегистрирован в DI контейнере
Решение: Проверьте MauiProgram.cs - DbContext должен быть добавлен
```

#### 3. "Migration error with Npgsql"
```
Причина: Версия Npgsql несовместима
Решение:
dotnet package remove Npgsql.EntityFrameworkCore.PostgreSQL
dotnet package add Npgsql.EntityFrameworkCore.PostgreSQL@8.0.0
```

#### 4. На iOS MAUI не собирается
```
Причина: Отсутствует Xcode или DeviceSupport файлы
Решение:
xcode-select --install
dotnet workload restore
sudo rm -rf ~/Library/Developer/Xcode/iOS\ Support
```

---

## 📊 Performance Optimization

### Оптимизация релиза

```bash
# Включить trimming (удаляет неиспользуемый код)
dotnet publish -f net8.0-android -c Release \
  /p:PublishTrimmed=true

# Включить ReadyToRun compilation
dotnet publish -f net8.0-maccatalyst -c Release \
  /p:TieredCompilationFast=true

# Включить optimization
dotnet publish -f net8.0-windows10.0.19041.0 -c Release \
  /p:DebugType=none
```

### Профилирование

```bash
# Использовать встроенный профайлер
# В Visual Studio: Debug → Performance Profiler

# Или командной строкой (macOS)
instruments -t "Allocations" <app_path>
```

---

## 🔐 Code Signing

### macOS Code Signing

```bash
# Показать доступные сертификаты
security find-identity -v -p codesigning

# Подпись app bundle
codesign --deep --force --verify --verbose \
  --sign "Developer ID Application" \
  bin/Release/net8.0-maccatalyst/TourGuide.app
```

### iOS Code Signing (Xcode)

```bash
# В Xcode:
# 1. Выберите Team
# 2. Выберите Bundle Identifier
# 3. Выберите Signing Certificate
# 4. Выберите Provisioning Profile
```

---

## 🚀 CI/CD Pipeline (GitHub Actions)

### .github/workflows/build.yml

```yaml
name: Build and Deploy

on:
  push:
    branches: [ main, develop ]

jobs:
  build-macos:
    runs-on: macos-latest
    steps:
      - uses: actions/checkout@v2
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v2
        with:
          dotnet-version: '8.0'
      
      - name: Install MAUI workload
        run: dotnet workload install maui
      
      - name: Restore
        run: dotnet restore
      
      - name: Build macOS
        run: dotnet build -f net8.0-maccatalyst -c Release
      
      - name: Build iOS
        run: dotnet build -f net8.0-ios -c Release

  build-windows:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v2
      - uses: actions/setup-dotnet@v2
        with:
          dotnet-version: '8.0'
      - run: dotnet workload install maui
      - run: dotnet restore
      - run: dotnet build -f net8.0-windows10.0.19041.0 -c Release

  build-android:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      - uses: actions/setup-dotnet@v2
        with:
          dotnet-version: '8.0'
      - run: dotnet workload install maui
      - run: dotnet restore
      - run: dotnet build -f net8.0-android -c Release
      - uses: actions/upload-artifact@v2
        with:
          name: android-app
          path: bin/Release/net8.0-android/*.aab
```

---

## 🎯 Release Checklist

### Перед выпуском версии:

- [ ] Все тесты проходят
- [ ] Не было критических ошибок при сборке
- [ ] Обновлена версия в csproj
- [ ] Обновлен CHANGELOG
- [ ] Обновлена документация
- [ ] Протестировано на всех поддерживаемых платформах
- [ ] Проделана проверка безопасности кода
- [ ] Созданы релиз-ноты

### Версионирование

```xml
<!-- TourGuide.csproj -->
<PropertyGroup>
    <ApplicationVersion>1</ApplicationVersion>
    <ApplicationDisplayVersion>1.0.0</ApplicationDisplayVersion>
</PropertyGroup>
```

**Формат**: `MAJOR.MINOR.PATCH`
- `MAJOR`: Крупные изменения
- `MINOR`: Новые функции
- `PATCH`: Исправления баков

---

## 📱 Распределение

### macOS App Store

1. Подготовить кода (see macOS Code Signing)
2. Собрать релиз
3. Загрузить на App Store Connect
4. Отправить на рецензию

### iOS App Store

1. Создать App ID в Apple Developer
2. Создать Provisioning Profile
3. Подготовить скриншоты и описание
4. Собрать дистрибутивный IPA
5. Загрузить через Xcode или Application Loader
6. Отправить на рецензию

### Android Google Play

1. Создать аккаунт разработчика Google Play
2. Создать приложение
3. Собрать релиз AAB
4. Подписать AAB
5. Загрузить в Google Play Console
6. Заполнить информацию о приложении
7. Отправить на рецензию

### Windows Microsoft Store

1. Зарегистрировать приложение
2. Собрать MSIX пакет
3. Загрузить в Partner Center
4. Отправить на сертификацию

---

## 🔍 Post-Release

### Мониторинг

```bash
# Просмотр логов крашей в App Store
# iOS: TestFlight > Build > Crashes
# Android: Google Play Console > Analytics > Crashes

# Просмотр рейтинга пользователей
# macOS: App Store > Reviews
# iOS: App Store > Reviews
# Android: Google Play > Reviews
```

### Обновления

```bash
# Для срочных патчей
git tag -a v1.0.1 -m "Hotfix: Critical bug fix"
git push origin v1.0.1
# CI/CD повторно собирает и отправляет
```

---

## 📚 Ресурсы

- [MAUI Deployment Docs](https://learn.microsoft.com/en-us/dotnet/maui/deployment/)
- [Mac App Store Distribution](https://learn.microsoft.com/en-us/dotnet/maui/mac-catalyst/app-store-distribution)
- [iOS App Store Distribution](https://developer.apple.com/app-store/)
- [Google Play Distribution](https://play.google.com/console/about/)
- [Microsoft Store Distribution](https://partner.microsoft.com/en-us/dashboard/microsoftstore/overview)

---

**Версия документации**: 1.0.0  
**Последнее обновление**: 2024-05-18
