namespace ZeldaGame.GameScripts.Interfaces;

public interface IEnemy : IGameObject, ICollidable
{
    event System.Action<IProjectile> ProjectileSpawned;
    bool IsCollidable { get; set; }
    bool IsAlive { get; set; }
    double Health { get; set; }

    // Enemies that can't be killed don't keep the room's doors shut
    bool IsKillable { get; }

    void Attack();
    void OnCollideWithObject(ICollidable target, CollisionSide side);
    void LoadContent();
}