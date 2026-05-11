namespace Pr2.ModulesAndDi.Services;

public interface ILifetimeDemo
{
    Guid Id { get; }
    string Lifetime { get; }
}
