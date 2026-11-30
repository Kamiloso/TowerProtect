using System;
using TowerProtect.Domain.Client.Rendering.Model;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Model.Gameplay.Entities;

public enum EntityType : byte
{
    None = default,
    Player = 1,
    Animal = 2,
    Monster = 3,
    Insect = 4,
    Sniper = 5,
    Machine = 6,
    Drone = 7,
    Projectile = 8,
    EnemyProjectile = 9,
    Fruit = 10,
    MagicCrystal = 11,
    RootSentiel = 12,
}

public static class EntityTypeExtensions
{
    public static string GetTextureName(this EntityType self)
        => Enum.GetName(self) ?? Assets.Unknown;

    public static bool IsSmall(this EntityType self)
        => self is EntityType.Projectile or EntityType.EnemyProjectile or EntityType.Fruit;

    public static bool IsMedium(this EntityType self)
        => !self.IsSmall() && !self.IsLarge();

    public static bool IsLarge(this EntityType self)
        => self is EntityType.Machine;

    public static bool IsControllable(this EntityType self)
        => self is EntityType.Player or EntityType.Animal or EntityType.Monster
        or EntityType.Insect or EntityType.Sniper or EntityType.Machine
        or EntityType.Drone or EntityType.MagicCrystal;

    public static bool IsShootable(this EntityType self)
        => self is EntityType.Projectile or EntityType.EnemyProjectile;

    public static Vec2 GetSize(this EntityType self)
        => new(self.GetSide());

    public static double GetSide(this EntityType self) => 0 switch
    {
        _ when self.IsSmall() => 0.6,
        _ when self.IsMedium() => 0.8,
        _ when self.IsLarge() => 1.1,
        _ => 0.8
    };

    public static Layer GetDisplayLayer(this EntityType self, bool isMain) => 0 switch
    {
        _ when self is EntityType.Player => Layer.Player.SubLayer(isMain ? 10 : 0),
        _ when self.IsControllable() => Layer.Entity,
        _ when self is EntityType.Projectile => Layer.Projectile,
        _ when self is EntityType.EnemyProjectile => Layer.EnemyProjectile,
        _ => default
    };
}
