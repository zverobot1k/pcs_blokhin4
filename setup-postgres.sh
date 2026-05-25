#!/bin/bash

# PostgreSQL Setup Script for TourGuide Application

echo "🔧 Инициализация PostgreSQL для TourGuide..."

# Проверка, установлен ли PostgreSQL
if ! command -v psql &> /dev/null; then
    echo "❌ PostgreSQL не установлен. Пожалуйста, установите PostgreSQL."
    echo "macOS: brew install postgresql"
    echo "Linux: sudo apt-get install postgresql"
    echo "Windows: Загрузите с https://www.postgresql.org/download/"
    exit 1
fi

echo "✅ PostgreSQL найден"

# Проверка, запущен ли PostgreSQL
if ! pg_isready -h localhost -p 5432 > /dev/null 2>&1; then
    echo "⚠️  PostgreSQL не запущен. Попытка старта..."
    
    if [[ "$OSTYPE" == "darwin"* ]]; then
        brew services start postgresql
    elif [[ "$OSTYPE" == "linux-gnu"* ]]; then
        sudo systemctl start postgresql
    fi
    
    sleep 3
fi

echo "✅ PostgreSQL запущен"

# Создание базы данных
echo "📦 Создание базы данных 'tour_guide'..."

psql -U postgres -c "CREATE DATABASE tour_guide;" 2>/dev/null || echo "ℹ️  База 'tour_guide' уже существует"

# Создание пользователя (если нужно)
echo "👤 Проверка пользователя PostgreSQL..."

psql -U postgres -c "ALTER USER postgres WITH PASSWORD 'postgres';" 2>/dev/null

echo ""
echo "✅ Инициализация завершена!"
echo ""
echo "📝 Строка подключения:"
echo "   Host=localhost;Port=5432;Database=tour_guide;Username=postgres;Password=postgres"
echo ""
echo "🚀 Вы можете запустить .NET приложение:"
echo "   dotnet run"
echo ""
