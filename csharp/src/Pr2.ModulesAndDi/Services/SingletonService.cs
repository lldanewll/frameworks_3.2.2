namespace Pr2.ModulesAndDi.Services;

public sealed class SingletonService : ILifetimeDemo
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Lifetime => "Singleton";
}
