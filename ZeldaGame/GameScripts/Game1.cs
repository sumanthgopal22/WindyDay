using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using ZeldaGame.GameScripts.Interfaces;
using ZeldaGame.GameScripts.Screens;
using ZeldaGame.GameScripts.StateMachine;

namespace ZeldaGame;

public class Game1 : Core
{
    // Controllers
    public List<IController> ControllerList { get; private set; }

    // Player
    public IPlayer Player { get; private set; }

    // Screens
    public IScreen CurrentScreen { get; set; }
    public IScreen MainMenuScreen { get; private set; }
    public IScreen GameplayScreen { get; private set; }
    public IScreen GameOverScreen { get; private set; }
    public IScreen GameWinScreen { get; private set; }
    public IScreen ItemSelectScreen { get; private set; }

    // State machine
    public GameStateMachine GameStateMachine { get; set; }

    // ===================================================================================

    // The game is laid out at the NES screen size times 4 (256x176 * 4).
    // GameWidth/GameHeight describe the ROOM area only.
    public const int GameWidth = 1024;
    public const int GameHeight = 704;

    // Total vertical content = HUD (256) + room (704).
    // Menus and gameplay both fill this full content area.
    public const int TotalGameHeight = 256 + GameHeight;   // 960

    private const int WindowWidth = 768;
    // 768 * (960 / 1024) = 720 — fits HUD + room with no clipping.
    private const int WindowHeight = 720;
    public const float WindowScale = (float)WindowWidth / GameWidth;

    // No uncovered area now, but keep the constant for consistency / future changes.
    private const float LetterboxY = 0f;

    public Game1() : base("Sprint 0 Game", WindowWidth, WindowHeight, false)
    {
    }

    protected override void Initialize()
    {
        // Initialize player //
        Player = new Player();

        // Initialize screens
        MainMenuScreen = new MainMenuScreen(this);
        GameplayScreen = new GameplayScreen(this);
        GameOverScreen = new GameOverScreen(this);
        GameWinScreen = new GameWinScreen(this);
        ItemSelectScreen = new ItemSelectScreen(this);
        CurrentScreen = MainMenuScreen;

        // Initialize state machine
        GameStateMachine = new GameStateMachine(this);

        //Keyboard controls for Link
        KeyboardController keyboardController = new KeyboardController();
        keyboardController.RegisterHeldCommand(Keys.D, new MoveRightCommand(Player));
        keyboardController.RegisterHeldCommand(Keys.A, new MoveLeftCommand(Player));
        keyboardController.RegisterHeldCommand(Keys.W, new MoveUpCommand(Player));
        keyboardController.RegisterHeldCommand(Keys.S, new MoveDownCommand(Player));
        keyboardController.RegisterPressCommand(Keys.Z, new SwingSwordCommand(Player));
        keyboardController.RegisterPressCommand(Keys.X, new UseEquippedItemCommand(Player));
        keyboardController.RegisterPressCommand(Keys.N, new SwingSwordCommand(Player));
        keyboardController.RegisterPressCommand(Keys.M, new UseEquippedItemCommand(Player));
        keyboardController.RegisterPressCommand(Keys.D1, new UseItemCommand(Player, ProjectileType.Boomerang));
        keyboardController.RegisterPressCommand(Keys.D2, new UseItemCommand(Player, ProjectileType.Arrow));
        keyboardController.RegisterPressCommand(Keys.D3, new UseItemCommand(Player, ProjectileType.Bomb));
        keyboardController.RegisterPressCommand(Keys.D4, new UseItemCommand(Player, ProjectileType.Boomerang));

        // Arrow key controls
        keyboardController.RegisterHeldCommand(Keys.Up, new MoveUpCommand(Player));
        keyboardController.RegisterHeldCommand(Keys.Down, new MoveDownCommand(Player));
        keyboardController.RegisterHeldCommand(Keys.Right, new MoveRightCommand(Player));
        keyboardController.RegisterHeldCommand(Keys.Left, new MoveLeftCommand(Player));

        // For reseting game state and quitting the game
        keyboardController.RegisterPressCommand(Keys.R, new ResetGameCommand(this));
        keyboardController.RegisterPressCommand(Keys.Q, new QuitGameCommand());

        ControllerList = [keyboardController];

        base.Initialize();
    }

    protected override void LoadContent()
    {
        // Load sprite factories before the gameplay screen creates room entities.
        EnemySpriteFactory.Instance.LoadTextures();
        ItemSpriteFactory.Instance.LoadTextures();
        LinkSpriteFactory.Instance.LoadTextures();

        // Sound effects
        SoundManager.Instance.LoadContent(Content);

        // Player
        Player.LoadContent();

        // Screens
        MainMenuScreen.LoadContent(Content, GraphicsDevice);
        GameplayScreen.LoadContent(Content, GraphicsDevice);
        ItemSelectScreen.LoadContent(Content, GraphicsDevice);
        GameOverScreen.LoadContent(Content, GraphicsDevice);
        GameWinScreen.LoadContent(Content, GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        GameStateMachine.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {

        GraphicsDevice.Clear(Color.Black);

        // These screens set up their own SpriteBatch camera so they can slide around.
        if (CurrentScreen is GameplayScreen || CurrentScreen is ItemSelectScreen)
        {
            if (CurrentScreen is GameplayScreen gameplay)
            {
                gameplay.Draw(SpriteBatch, gameTime, new Vector2(0f, LetterboxY));
            }
            else
            {
                CurrentScreen.Draw(SpriteBatch, gameTime);
            }
        }
        else
        {
            Matrix scale = Matrix.CreateScale(WindowScale);
            Matrix letterbox = scale * Matrix.CreateTranslation(0f, LetterboxY, 0f);
            SpriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: letterbox);
            CurrentScreen.Draw(SpriteBatch, gameTime);
            SpriteBatch.End();
        }

        base.Draw(gameTime);
    }

    public void ChangeState(IState state)
    {
        GameStateMachine.ChangeState(state);
    }

    public void ResetLevel()
    {
        if (GameplayScreen is GameplayScreen gameplayScreen)
        {
            gameplayScreen.Reset();
        }
    }
}