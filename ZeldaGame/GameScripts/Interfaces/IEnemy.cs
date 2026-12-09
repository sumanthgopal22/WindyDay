namespace ZeldaGame;

public interface IEnemy : IGameObject, ICollidable
{
    event System.Action<IProjectile> ProjectileSpawned;
    bool IsCollidable { get; set; }
    bool IsAlive { get; set; }
    double Health { get; set; }

    void Attack();
    void OnCollideWithObject(ICollidable target, CollisionSide side);
    void LoadContent();
}