namespace TowerProtect.Domain.Model.Scopes;

public abstract record StartScope
{
    public abstract ScopeType Type { get; }
}
