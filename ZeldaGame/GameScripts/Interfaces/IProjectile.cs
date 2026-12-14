namespace ZeldaGame.GameScripts.Interfaces;

public interface IProjectile : ICollidable, IGameObject
{
    double Damage { get; }
    bool IsActive { get; }
    bool isHostile { get; }

    // Only used by enemy projectiles: can Link's shield stop this?
    bool CanBeBlockedByShield { get; }

    // True once this projectile has already hit (or been blocked by) Link,
    // so it can't hurt him again every frame it overlaps him
    bool HasHitPlayer { get; }

    void OnCollideWithObject(ICollidable target, CollisionSide side);
    void OnCollideWithEnemy(ICollidable target, CollisionSide side);
    void OnHitPlayer();

}