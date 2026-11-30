namespace TowerProtect.Domain.Model.Scopes.Start;

public record StartMenuScope : StartScope
{
    public override ScopeType Type => ScopeType.Menu;
}
