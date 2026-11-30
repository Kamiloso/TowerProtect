namespace TowerProtect.Domain.Model.Scopes.Start;

public record StartLocalScope : StartScope
{
    public override ScopeType Type => ScopeType.Local;
}
