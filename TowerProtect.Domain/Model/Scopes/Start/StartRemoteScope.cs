namespace TowerProtect.Domain.Model.Scopes.Start;

public record StartRemoteScope : StartScope
{
    public override ScopeType Type => ScopeType.Remote;
}
