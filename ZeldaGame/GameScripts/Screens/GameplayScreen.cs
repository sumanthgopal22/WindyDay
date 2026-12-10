using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Tilemapping;

namespace ZeldaGame.GameScripts.Screens
{
    public class GameplayScreen : IScreenGameplay
    {
        private const int HUDHeight = 256;
        private readonly string[] roomFiles =
        {
            "levels/d01r03.xml", "levels/d01r04.xml", "levels/d01r05.xml",
            "levels/d01r06.xml", "levels/d01r07.xml", "levels/d01r08.xml",
            "levels/d01r09.xml", "levels/d01r11.xml", "levels/d01r12.xml",
            "levels/d01r13.xml", "levels/d01r14.xml", "levels/d01r15.xml",
            "levels/d01r17.xml", "levels/d01r18.xml", "levels/d01r19.xml",
            "levels/d01r20.xml", "levels/d02r01.xml"
        };

        private readonly Game1 game;
        private readonly EntitySpawner spawner = new();
        private readonly RoomManager roomManager;
        private readonly RoomCollisionResolver collisionResolver = new();

        private KeyboardState previousKeyboardState;
        private HUD hud;

        public GameplayScreen(Game1 game)
        {
            this.game = game;
            roomManager = new RoomManager(spawner);
            LevelFile = roomFiles[0];

            game.Player.ProjectileSpawned += projectile =>
            {
                if (roomManager.CurrentRoom != null)
                {
                    roomManager.CurrentRoom.Entities.Projectiles.Add(projectile);
                }
            };
            game.PlayerTwo.ProjectileSpawned += projectile =>
            {
                if (roomManager.CurrentRoom != null)
                {
                    roomManager.CurrentRoom.Entities.Projectiles.Add(projectile);
                }
            };
        }

        public Tilemap Tilemap => roomManager.CurrentRoom?.Tilemap;
        public Rectangle RoomBounds => roomManager.CurrentRoom?.Bounds ?? Rectangle.Empty;
        public string LevelFile { get; private set; }

        public void LoadContent(ContentManager content, GraphicsDevice device)
        {
            roomManager.LoadRoom(LevelFile, game);
            previousKeyboardState = Keyboard.GetState();
            hud = new HUD(game);
            hud.LoadContent(device);
        }

        public void Update(GameTime gameTime)
        {
            KeyboardState currentKeyboardState = Keyboard.GetState();

            if (currentKeyboardState.IsKeyDown(Keys.E) && previousKeyboardState.IsKeyUp(Keys.E))
            {
                MediaPlayer.IsMuted = !MediaPlayer.IsMuted;
            }
            previousKeyboardState = currentKeyboardState;

            float deltaSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (roomManager.IsTransitioning)
            {
                roomManager.UpdateTransition(deltaSeconds, game);
                if (!roomManager.IsTransitioning && roomManager.CurrentRoom != null)
                {
                    LevelFile = roomManager.CurrentRoom.LevelFile;
                }
                return;
            }

            roomManager.UpdateCooldowns(deltaSeconds);

            game.Player.Update(gameTime);
            if (game.IsTwoPlayerMode)
            {
                game.PlayerTwo.Update(gameTime);
            }
            if (roomManager.TryStartTransition(game))
            {
                return;
            }

            RoomState currentRoom = roomManager.CurrentRoom;
            if (currentRoom == null)
            {
                return;
            }

            RoomEntities entities = currentRoom.Entities;

            for (int i = entities.SpawnEffects.Count - 1; i >= 0; i--)
            {
                EnemySpawnEffect spawnEffect = entities.SpawnEffects[i];
                spawnEffect.Update(gameTime);
                if (spawnEffect.IsFinished)
                {
                    entities.SpawnEffects.RemoveAt(i);
                }
            }

            if (!entities.IsSpawning)
            {
                foreach (IEnemy enemy in entities.Enemies)
                {
                    enemy.Update(gameTime);
                }
            }

            foreach (IItem item in entities.Items)
            {
                item.Update(gameTime);
            }

            for (int i = entities.Projectiles.Count - 1; i >= 0; i--)
            {
                IProjectile projectile = entities.Projectiles[i];
                projectile.Update(gameTime);
                if (!projectile.IsActive)
                {
                    entities.Projectiles.RemoveAt(i);
                }
            }

            for (int i = entities.DeathEffects.Count - 1; i >= 0; i--)
            {
                EnemyDeathEffect deathEffect = entities.DeathEffects[i];
                deathEffect.Update(gameTime);
                if (deathEffect.IsFinished)
                {
                    entities.DeathEffects.RemoveAt(i);
                }
            }

            collisionResolver.Resolve(game, currentRoom);

            // Does effect when a enemy dies
            foreach (IEnemy enemy in entities.Enemies)
            {
                if (!enemy.IsAlive)
                {
                    Vector2 enemyCenter = enemy.BoundingBox.Center.ToVector2();
                    entities.DeathEffects.Add(new EnemyDeathEffect(enemyCenter));

                    IItem drop = EnemyDropRules.CreateDrop(enemy);
                    if (drop != null)
                    {
                        entities.Items.Add(drop);
                    }
                }
            }

            entities.Enemies.RemoveAll(enemy => !enemy.IsAlive);
            entities.Items.RemoveAll(item => !item.IsActive);

            if (roomManager.TryTriggerTrap(game))
            {
                LevelFile = roomManager.CurrentRoom.LevelFile;
            }
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
        {
            Draw(spriteBatch, gameTime, Vector2.Zero);
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime, Vector2 screenOffset)
        {
            RoomState currentRoom = roomManager.CurrentRoom;
            if (currentRoom == null)
            {
                return;
            }

            if (!roomManager.IsTransitioning)
            {
                DrawRoomWithCamera(spriteBatch, currentRoom, gameTime, screenOffset, drawPlayers: true);
                DrawHud(spriteBatch, screenOffset);
                return;
            }

            var (_, sourceOffset, destinationOffset) = roomManager.GetTransitionOffsets(screenOffset);
            DrawRoomWithCamera(spriteBatch, currentRoom, gameTime, sourceOffset, drawPlayers: true);
            DrawRoomWithCamera(spriteBatch, roomManager.ActiveTransition.Destination, gameTime, destinationOffset, drawPlayers: false);
            DrawHud(spriteBatch, screenOffset);
        }

        private void DrawHud(SpriteBatch spriteBatch, Vector2 screenOffset)
        {
            Matrix scale = Matrix.CreateScale(Game1.WindowScale, Game1.WindowScale, 1f);
            Matrix hudTransform = Matrix.CreateTranslation(screenOffset.X, screenOffset.Y, 0f) * scale;
            spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: hudTransform);
            hud.Draw(spriteBatch, LevelFile);
            spriteBatch.End();
        }

        private void DrawRoomWithCamera(
            SpriteBatch spriteBatch,
            RoomState room,
            GameTime gameTime,
            Vector2 offset,
            bool drawPlayers
        )
        {
            Matrix scale = Matrix.CreateScale(Game1.WindowScale, Game1.WindowScale, 1f);
            Matrix camera = Matrix.CreateTranslation(offset.X, offset.Y + HUDHeight, 0f) * scale;
            spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: camera);
            DrawRoom(spriteBatch, room, gameTime, drawPlayers);
            spriteBatch.End();
        }

        private void DrawRoom(SpriteBatch spriteBatch, RoomState room, GameTime gameTime, bool drawPlayers)
        {
            room.Tilemap.Draw(spriteBatch);

            foreach (IProjectile projectile in room.Entities.Projectiles)
            {
                projectile.Draw(gameTime);
            }

            // Hide enemies while their room scrolls in and while their spawn clouds play
            bool enemiesVisible = room == roomManager.CurrentRoom && !room.Entities.IsSpawning;
            if (enemiesVisible)
            {
                foreach (IEnemy enemy in room.Entities.Enemies)
                {
                    enemy.Draw(gameTime);
                }
            }

            foreach (EnemySpawnEffect spawnEffect in room.Entities.SpawnEffects)
            {
                spawnEffect.Draw(gameTime);
            }

            foreach (EnemyDeathEffect deathEffect in room.Entities.DeathEffects)
            {
                deathEffect.Draw(gameTime);
            }

            foreach (IItem item in room.Entities.Items)
            {
                item.Draw(gameTime);
            }

            if (drawPlayers)
            {
                game.Player.Draw(gameTime);
                if (game.IsTwoPlayerMode)
                {
                    game.PlayerTwo.Draw(gameTime);
                }
            }
        }

        public void Reset()
        {
            roomManager.ClearAll();
            game.Player.Reset();
            game.PlayerTwo.Reset();
            LevelFile = roomFiles[0];
            roomManager.LoadRoom(LevelFile, game);
        }
    }
}