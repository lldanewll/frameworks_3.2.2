namespace Pr2.ModulesAndDi.Services;

public sealed class TransientService : ILifetimeDemo
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Lifetime => "Transient";
}
