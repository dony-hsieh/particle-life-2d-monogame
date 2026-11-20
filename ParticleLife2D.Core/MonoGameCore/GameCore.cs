using Apos.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.Core.MonoGameCore.Gui;
using ParticleLife2D.Core.MonoGameCore.Input;
using System;
using System.IO;

namespace ParticleLife2D.Core.MonoGameCore;

public class GameCore : Game
{
    private static GameCore _instance;

    public static GameCore Instance => _instance;

    public static GraphicsDeviceManager Graphics { get; private set; }
    public static new GraphicsDevice GraphicsDevice { get; private set; }
    public static new ContentManager Content { get; private set; }
    public static SpriteBatch SpriteBatch { get; private set; }
    public static ShapeBatch ShapeBatch { get; private set; }
    public static InputManager Input { get; private set; }
    public static GuiRenderer GuiRenderer { get; private set; }

    public GameCore(string title)
    {
        // Ensure that multiple cores are not created.
        if (_instance != null)
        {
            throw new InvalidOperationException("Only a single Core instance can be created");
        }
        _instance = this;

        // Create GraphicsDeviceManager
        Graphics = new GraphicsDeviceManager(this)
        {
            GraphicsProfile = GraphicsProfile.HiDef,
            SynchronizeWithVerticalRetrace = false
        };

        // Setup GraphicsDeviceManager
        var displayMode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
        Graphics.PreferredBackBufferWidth = displayMode.Width;
        Graphics.PreferredBackBufferHeight = displayMode.Height;
        Graphics.HardwareModeSwitch = false;  // Use borderless fullscreen
        Graphics.IsFullScreen = true;

        // Configure ContentManager
        Content = base.Content;
        Content.RootDirectory = Path.Combine(AppContext.BaseDirectory, "Content");

        // Set to variable step time
        IsFixedTimeStep = false;
        // Prevent sleeping when the game window is out of focus
        InactiveSleepTime = TimeSpan.Zero;
        IsMouseVisible = true;

        Window.Title = title;
    }

    protected override void Initialize()
    {
        // Initialize GraphicsDevice first
        GraphicsDevice = base.GraphicsDevice;

        SpriteBatch = new SpriteBatch(GraphicsDevice);
        ShapeBatch = new ShapeBatch(GraphicsDevice);
        Input = new InputManager();
        GuiRenderer = new GuiRenderer(this, GraphicsDevice, Input);

        // Game.Initialize() method will also call Game.LoadContent() method
        base.Initialize();
    }

    protected override void UnloadContent()
    {
        GuiRenderer?.Dispose();
        Content.Unload();
    }

    protected override void Update(GameTime gameTime)
    {
        Input.Update();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        base.Draw(gameTime);
    }
}
