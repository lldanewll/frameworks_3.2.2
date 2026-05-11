#!/bin/bash

echo "=== Сценарий 1: Минимальный набор модулей (Core, Logging, Validation) ==="
cp src/Pr2.ModulesAndDi/appsettings.scenario1.json src/Pr2.ModulesAndDi/appsettings.json
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj
echo ""

echo "=== Сценарий 2: Модули с экспортом (Core, Validation, Export) ==="
cp src/Pr2.ModulesAndDi/appsettings.scenario2.json src/Pr2.ModulesAndDi/appsettings.json
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj
echo ""

echo "=== Сценарий 3: Все модули включая демонстрацию времен жизни ==="
cp src/Pr2.ModulesAndDi/appsettings.scenario3.json src/Pr2.ModulesAndDi/appsettings.json
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj
echo ""

echo "=== Ошибка: Отсутствующий модуль ==="
cp src/Pr2.ModulesAndDi/appsettings.error-missing.json src/Pr2.ModulesAndDi/appsettings.json
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj 2>&1 | head -5
echo ""

echo "=== Ошибка: Отсутствующая зависимость ==="
cp src/Pr2.ModulesAndDi/appsettings.error-dependency.json src/Pr2.ModulesAndDi/appsettings.json
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj 2>&1 | head -5
echo ""

# Восстановить основную конфигурацию
cp src/Pr2.ModulesAndDi/appsettings.scenario3.json src/Pr2.ModulesAndDi/appsettings.json
