using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Core;
using Pr2.ModulesAndDi.Services;

namespace Pr2.ModulesAndDi.Modules;

public sealed class LifetimeModule : IAppModule
{
    public string Name => "Lifetime";

    public IReadOnlyCollection<string> Requires => new[] { "Core" };

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<SingletonService>();
        services.AddTransient<TransientService>();
        services.AddSingleton<IAppAction, LifetimeAction>();
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        => Task.CompletedTask;

    private sealed class LifetimeAction : IAppAction
    {
        private readonly IServiceProvider _serviceProvider;

        public LifetimeAction(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public string Title => "Демонстрация времен жизни объектов";

        public Task ExecuteAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("\n=== Демонстрация времен жизни ===");

            // Singleton - один и тот же экземпляр
            var singleton1 = _serviceProvider.GetRequiredService<SingletonService>();
            var singleton2 = _serviceProvider.GetRequiredService<SingletonService>();

            Console.WriteLine($"Singleton #1: {singleton1.Id}");
            Console.WriteLine($"Singleton #2: {singleton2.Id}");
            Console.WriteLine($"Singleton одинаковые: {singleton1.Id == singleton2.Id}");

            // Transient - каждый раз новый экземпляр
            var transient1 = _serviceProvider.GetRequiredService<TransientService>();
            var transient2 = _serviceProvider.GetRequiredService<TransientService>();

            Console.WriteLine($"\nTransient #1: {transient1.Id}");
            Console.WriteLine($"Transient #2: {transient2.Id}");
            Console.WriteLine($"Transient разные: {transient1.Id != transient2.Id}");

            return Task.CompletedTask;
        }
    }
}
