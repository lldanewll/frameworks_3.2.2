using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Core;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

var enabled = configuration.GetSection("Modules").Get<string[]>() ?? Array.Empty<string>();

// Обнаружение модулей из текущей сборки
var discovered = ModuleCatalog.DiscoverFromAssembly(Assembly.GetExecutingAssembly());

// Обнаружение модулей из внешней папки modules
var modulesPath = Path.Combine(AppContext.BaseDirectory, "modules");
var externalModules = ModuleCatalog.DiscoverFromDirectory(modulesPath);

// Объединение модулей
var allModules = new Dictionary<string, IAppModule>(discovered, StringComparer.OrdinalIgnoreCase);
foreach (var kvp in externalModules)
{
    allModules[kvp.Key] = kvp.Value;
}

var ordered = ModuleCatalog.BuildExecutionOrder(allModules, enabled);

var services = new ServiceCollection();

foreach (var module in ordered)
{
    module.RegisterServices(services);
}

var provider = services.BuildServiceProvider();

foreach (var module in ordered)
{
    await module.InitializeAsync(provider, CancellationToken.None);
}

var actions = provider.GetServices<IAppAction>().ToArray();

Console.WriteLine("Запуск действий модулей");
foreach (var action in actions)
{
    Console.WriteLine($"Действие {action.Title}");
    await action.ExecuteAsync(CancellationToken.None);
}
