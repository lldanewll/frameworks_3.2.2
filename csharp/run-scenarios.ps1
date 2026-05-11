# Демонстрационные сценарии

Write-Host "=== Сценарий 1: Минимальный набор модулей (Core, Logging, Validation) ===" -ForegroundColor Green
Copy-Item src/Pr2.ModulesAndDi/appsettings.scenario1.json src/Pr2.ModulesAndDi/appsettings.json -Force
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj
Write-Host ""

Write-Host "=== Сценарий 2: Модули с экспортом (Core, Validation, Export) ===" -ForegroundColor Green
Copy-Item src/Pr2.ModulesAndDi/appsettings.scenario2.json src/Pr2.ModulesAndDi/appsettings.json -Force
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj
Write-Host ""

Write-Host "=== Сценарий 3: Все модули включая демонстрацию времен жизни ===" -ForegroundColor Green
Copy-Item src/Pr2.ModulesAndDi/appsettings.scenario3.json src/Pr2.ModulesAndDi/appsettings.json -Force
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj
Write-Host ""

Write-Host "=== Ошибка: Отсутствующий модуль ===" -ForegroundColor Yellow
Copy-Item src/Pr2.ModulesAndDi/appsettings.error-missing.json src/Pr2.ModulesAndDi/appsettings.json -Force
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj 2>&1 | Select-Object -First 5
Write-Host ""

Write-Host "=== Ошибка: Отсутствующая зависимость ===" -ForegroundColor Yellow
Copy-Item src/Pr2.ModulesAndDi/appsettings.error-dependency.json src/Pr2.ModulesAndDi/appsettings.json -Force
dotnet run --project src/Pr2.ModulesAndDi/Pr2.ModulesAndDi.csproj 2>&1 | Select-Object -First 5
Write-Host ""

# Восстановить основную конфигурацию
Copy-Item src/Pr2.ModulesAndDi/appsettings.scenario3.json src/Pr2.ModulesAndDi/appsettings.json -Force
Write-Host "Конфигурация восстановлена" -ForegroundColor Cyan
