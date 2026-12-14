using System;
using Microsoft.Xna.Framework;
using ZeldaGame.GameScripts.Common;
using ZeldaGame.GameScripts.Players;

namespace ZeldaGame.GameScripts.Interfaces;

public interface IPlayer : ICollidable
{
    event Action<IProjectile> ProjectileSpawned;

    bool IsActionPlaying { get; }
    bool IsIdle { get; set; }
    bool IsWalking { get; set; }
    bool IsUsingItem { get; set; }
    bool IsSwingingSword { get; set; }
    bool IsDamaged { get; set; }
    bool IsDead { get; set; }
    bool IsDeathAnimationComplete { get; }
    int Health { get; set; }
    int MaxHealth { get; set; }
    PlayerInventory Inventory { get; }

    new Rectangle BoundingBox { get; }
    Rectangle WallBoundingBox { get; }
    Vector2 Position { get; set; }
    SpriteDirection FacingDirection { get; }
    
    void CancelMovement();
    void MoveRight();
    void MoveLeft();
    void MoveUp();
    void MoveDown();
    void UseEquippedItem();
    void PickUpItem(IItem item);
    void DropHeldItem();

    void SwingSword();
    // Forget any projectiles Link has out, e.g. when he leaves the room they were in
    void ClearProjectiles();
    void UpdateSprite(GameTime gameTime);
    void ResetSprite();
    void LoadContent();
    void Draw(GameTime gameTime);
    void Update(GameTime gameTime);
    void ChangeState(IState state);
    void OnCollideWithEnemy(ICollidable target, CollisionSide side);
    void OnHitByProjectile(IProjectile projectile);
    void Reset();
}