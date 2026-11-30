using TowerProtect.Domain.Inventions.Interfaces;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract.Static;

public abstract class TemporaryEntity(Vec2 position, double lifetime)
    : StaticEntity(position), IUpdateAware
{
    private double _age = 0.0;

    public virtual void Update(double deltaTime)
    {
        _age += deltaTime;

        if (_age >= lifetime)
        {
            Kill();
        }
    }
}
