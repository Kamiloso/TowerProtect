using System;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract;

public abstract class Entity(Vec2 position, double rotation, int health)
{
    public Guid Guid { get; } = Guid.NewGuid();

    public ILocalEntityEnvironment? Environment { get; set; }
    public bool IsAttached => Environment is not null;

    public Vec2 Position { get; protected set; } = position;
    public double Rotation { get; protected set; } = rotation;
    public int Health { get; private set; } = health;

    public abstract EntityType Type { get; }
    public virtual bool RenderingActive => true;
    public virtual bool IsRoot => false;

    public EntityData EntityData => new(Guid, Type, Position, Rotation);

    public void Damage(int dmg)
    {
        Health = dmg < Health ? Health - dmg : 0;
        if (Health == 0)
        {
            BeforeDeath();
            Environment?.Detach(this);
            Environment = null;
        }
    }

    public void Kill() => Damage(int.MaxValue);

    protected virtual void BeforeDeath() { }
}
