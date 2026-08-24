using Hexa.NET.ImGui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Command.MainGame;
using ParticleLife2D.DesktopGL.Gui;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.Gui.Views;
using ParticleLife2D.DesktopGL.MonoGameCore;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.DesktopGL;

public class MainGame : GameCore
{
    private IServiceProvider _serviceProvider;

    // Draw parameters
    private readonly float _particleDrawRadius = 2.5f;

    // Simulation objects
    private Space _space;
    private IReadOnlyParticleTypeCollection _particleTypes;
    private IReadOnlyList<Particle> _particles;

    // Resources
    private SpriteFont _defaultFont;

    // Game objects
    private ICommandHandler _commandHandler;
    private FpsOverlay _fpsOverlay;
    private Camera2D _camera;

    // Gui objects
    private ControlWindowView _controlWindowView;

    public MainGame() : base("Particle Life")
    {
        
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(GraphicsDevice);

        // MainGame command handler
        services.AddKeyedSingleton<CommandHandler>(CommandHandlerInstanceKey.MainGame);
        services.AddKeyedSingleton<ICommandHandler, CommandHandler>(
            CommandHandlerInstanceKey.MainGame,
            (provider, key) => provider.GetRequiredKeyedService<CommandHandler>(key));
        services.AddKeyedSingleton<ICommandSender, CommandHandler>(
            CommandHandlerInstanceKey.MainGame,
            (provider, key) => provider.GetRequiredKeyedService<CommandHandler>(key));

        // Space command handler
        services.AddKeyedSingleton<CommandHandler>(CommandHandlerInstanceKey.Space);
        services.AddKeyedSingleton<ICommandHandler, CommandHandler>(
            CommandHandlerInstanceKey.Space,
            (provider, key) => provider.GetRequiredKeyedService<CommandHandler>(key));
        services.AddKeyedSingleton<ICommandSender, CommandHandler>(
            CommandHandlerInstanceKey.Space,
            (provider, key) => provider.GetRequiredKeyedService<CommandHandler>(key));

        // TODO : Space 的 options 資料可以封裝到管理模擬參數或設定的類別中，並將該類別註冊為單例服務
        services.AddSingleton(
            provider =>
            {
                var options = new SpaceOptions()
                {
                    Width = 1920,
                    Height = 1920,
                    ParticleTypeNumber = 7,
                    ParticleNumber = 8000,
                    FixedSimulationTimeStep = 1.0f / 60.0f
                };
                var commandHandler = provider.GetRequiredKeyedService<ICommandHandler>(CommandHandlerInstanceKey.Space);
                return new Space(options, commandHandler);
            });
        services.AddSingleton<ISpaceState>(provider => provider.GetRequiredService<Space>());

        // FpsOverlay
        services.AddSingleton<FpsOverlay>();

        // Camera2D
        services.AddSingleton(provider => new Camera2D(
            graphicsDevice: provider.GetRequiredService<GraphicsDevice>(),
            minZoom: 0.1f,
            maxZoom: 10.0f,
            zoomSensitivity: 0.2f));

        services.AddTransient<ColorScaleMappingFactory>();

        // Gui presenters
        services.AddTransient<ControlWindowPresenter>();
        services.AddTransient<SimulationSettingPresenter>();
        services.AddTransient<ParticleSettingPresenter>();
        services.AddTransient<AttractionFactorTablePresenter>();
        services.AddTransient<MinRadiusTablePresenter>();
        services.AddTransient<MaxRadiusTablePresenter>();
        services.AddTransient<DensityWeightTablePresenter>();

        // Gui views
        services.AddTransient<ControlWindowView>();
        services.AddTransient<SimulationSettingView>();
        services.AddTransient<ParticleSettingView>();
        services.AddTransient<AttractionFactorTableView>();
        services.AddTransient<MinRadiusTableView>();
        services.AddTransient<MaxRadiusTableView>();
        services.AddTransient<DensityWeightTableView>();
    }

    private void ConfigureCommandActions()
    {
        _commandHandler.AddCommandAction<ExitApplicationCommand>(
            command => Exit());

        _commandHandler.AddCommandAction<ChangeFpsVisibleCommand>(
            command => _fpsOverlay.Visible = command.Visible);

        _commandHandler.AddCommandAction<ResetCameraViewportCommand>(
            command =>
            {
                _camera.SetHardPosition(new Vector2(_space.Width * 0.5f, _space.Height * 0.5f));
                _camera.SetHardZoom(0.45f);
            });

        _commandHandler.AddCommandAction<ChangeCameraSettingsCommand>(
            command =>
            {
                _camera.ZoomSensitivity = command.ZoomSensitivity;
                _camera.ZoomSmoothness = command.ZoomSmoothness;
                _camera.PanningSmoothness = command.PanningSmoothness;
            });
    }

    protected override void Initialize()
    {
        base.Initialize();
        /* Main initialization logics */

        // Initialize service provider
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        // Initialize simulation
        _space = _serviceProvider.GetRequiredService<Space>();
        _particleTypes = _space.ParticleTypes;
        _particles = _space.Particles;

        // Initialize FpsOverlay
        _fpsOverlay = _serviceProvider.GetRequiredService<FpsOverlay>();
        _fpsOverlay.Position = new Vector2(5, 5);
        _fpsOverlay.Color = Color.White;

        // Initialize Camera2D
        _camera = _serviceProvider.GetRequiredService<Camera2D>();
        _camera.SetHardPosition(new Vector2(_space.Width * 0.5f, _space.Height * 0.5f));
        _camera.SetHardZoom(0.45f);

        // Initialize Gui
        _controlWindowView = _serviceProvider.GetRequiredService<ControlWindowView>();
        _controlWindowView.WindowSize = new NumVector2(
            500, GraphicsDevice.Viewport.Height - 5);
        _controlWindowView.WindowPosition = new NumVector2(
            GraphicsDevice.Viewport.Width - _controlWindowView.WindowSize.X, 0);

        // Initialize command handler of MainGame
        _commandHandler = _serviceProvider.GetRequiredKeyedService<ICommandHandler>(CommandHandlerInstanceKey.MainGame);
        ConfigureCommandActions();
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        _defaultFont = Content.Load<SpriteFont>("Fonts/DefaultFont");
    }

    protected override void UnloadContent()
    {
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        /* Main update logics */

        // Handle commands that were dispatched from last frame
        _commandHandler.HandleCommands();

        // Handle mouse events
        ImGuiIOPtr io = ImGui.GetIO();
        if (!io.WantCaptureMouse)
        {
            _camera.UpdateMouseOperations(Input.Mouse);
        }

        // Update camera
        _camera.Update(gameTime, Input.Mouse);

        // Update fps
        _fpsOverlay.Update(gameTime);

        // Update simulation
        _space.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        /* Main drawing logics */
        // Draw particles
        ShapeBatch.Begin(view: _camera.GetTransformMatrix());
        foreach (Particle p in _particles)
        {
            ShapeBatch.FillCircle(p.Position, _particleDrawRadius, _particleTypes[p.TypeId]);
        }
        ShapeBatch.End();

        // Draw fps overlay
        SpriteBatch.Begin();
        _fpsOverlay.Draw(SpriteBatch, _defaultFont);
        SpriteBatch.End();

        // Draw gui
        GuiRenderer.BeforeLayout(gameTime);
        _controlWindowView.Render();
        GuiRenderer.AfterLayout();

        base.Draw(gameTime);
    }
}
