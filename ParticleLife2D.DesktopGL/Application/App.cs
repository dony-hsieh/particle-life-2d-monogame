using Apos.Shapes;
using Hexa.NET.ImGui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.DesktopGL.Application.Gui;
using ParticleLife2D.DesktopGL.Application.Gui.Presenters;
using ParticleLife2D.DesktopGL.Application.Gui.Views;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.MonoGameCore;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using ParticleLife2D.DesktopGL.MouseTools;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.DesktopGL.Application;

public class App : GameCore
{
    private IServiceProvider _serviceProvider;

    // Drawing parameters
    private readonly float _particleDrawRadius = 2.5f;
    private readonly float _spaceBorderPathRadius = 2.5f;
    private readonly float _partitioningGridPathRadius = 1.0f;
    private readonly Color _spaceBorderColor = new(71, 198, 7, 200);
    private readonly Color _partitioningGridColor = new(71, 198, 7, 100);

    // Resources
    private SpriteFont _defaultFont;

    // Simulation objects
    private Space _space;
    private IReadOnlyParticleTypeCollection _particleTypes;
    private IReadOnlyList<Particle> _particles;

    // Core objects
    private ICommandHandler _commandHandler;
    private AppState _appState;
    private FpsOverlay _fpsOverlay;
    private Camera2D _camera;
    private WorldCursor _worldCursor;
    private MouseToolInvoker _mouseToolInvoker;

    // Gui objects
    private ControlWindowView _controlWindowView;

    // Command flags
    private bool _particleTypeNumberChangedFlag = false;

    public App() : base("Particle Life")
    {
        
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(GraphicsDevice);

        // App command handler
        services.AddKeyedSingleton<CommandHandler>(CommandHandlerServiceKey.App);
        services.AddKeyedSingleton<ICommandHandler, CommandHandler>(
            CommandHandlerServiceKey.App,
            (provider, key) => provider.GetRequiredKeyedService<CommandHandler>(key));
        services.AddKeyedSingleton<ICommandSender, CommandHandler>(
            CommandHandlerServiceKey.App,
            (provider, key) => provider.GetRequiredKeyedService<CommandHandler>(key));

        // Space command handler
        services.AddKeyedSingleton<CommandHandler>(CommandHandlerServiceKey.Space);
        services.AddKeyedSingleton<ICommandHandler, CommandHandler>(
            CommandHandlerServiceKey.Space,
            (provider, key) => provider.GetRequiredKeyedService<CommandHandler>(key));
        services.AddKeyedSingleton<ICommandSender, CommandHandler>(
            CommandHandlerServiceKey.Space,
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
                var commandHandler = provider.GetRequiredKeyedService<ICommandHandler>(CommandHandlerServiceKey.Space);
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

        // AppState
        services.AddSingleton<AppState>();
        services.AddSingleton<IAppState, AppState>(
            provider => provider.GetRequiredService<AppState>());

        services.AddTransient<ColorScaleMappingFactory>();
        services.AddTransient<ParticleTypePopupPickerViewFactory>();

        // Gui presenters
        services.AddTransient<ControlWindowPresenter>();
        services.AddTransient<SimulationSettingPresenter>();
        services.AddTransient<ParticleSettingPresenter>();
        services.AddTransient<AttractionFactorTablePresenter>();
        services.AddTransient<MinRadiusTablePresenter>();
        services.AddTransient<MaxRadiusTablePresenter>();
        services.AddTransient<DensityWeightTablePresenter>();
        services.AddTransient<MouseToolPresenter>();

        // Gui views
        services.AddTransient<ControlWindowView>();
        services.AddTransient<SimulationSettingView>();
        services.AddTransient<ParticleSettingView>();
        services.AddTransient<AttractionFactorTableView>();
        services.AddTransient<MinRadiusTableView>();
        services.AddTransient<MaxRadiusTableView>();
        services.AddTransient<DensityWeightTableView>();
        services.AddTransient<MouseToolView>();

        // World cursor
        services.AddSingleton<WorldCursor>();

        // Mouse tool invoker
        services.AddSingleton<MouseToolInvoker>();
    }

    private void ConfigureCommandActions()
    {
        _commandHandler.AddCommandAction<ExitApplicationCommand>(
            command => Exit());

        _commandHandler.AddCommandAction<ChangeFpsOverlayVisibleCommand>(
            command => _appState.FpsOverlayVisible = command.Visible);

        _commandHandler.AddCommandAction<ChangeSpaceBorderVisibleCommand>(
            command => _appState.SpaceBorderVisible = command.Visible);

        _commandHandler.AddCommandAction<ChangePartitioningGridVisibleCommand>(
            command => _appState.PartitioningGridVisible = command.Visible);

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

        _commandHandler.AddCommandAction<ParticleTypeNumberChangedCommand>(
            command => _particleTypeNumberChangedFlag = true);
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
        _fpsOverlay.Position = new Vector2(0, 0);
        _fpsOverlay.Color = Color.White;
        Vector2 fpsSize = _fpsOverlay.GetMeasuringSize(_defaultFont);

        // Initialize Camera2D
        _camera = _serviceProvider.GetRequiredService<Camera2D>();
        _camera.SetHardPosition(new Vector2(_space.Width * 0.5f, _space.Height * 0.5f));
        _camera.SetHardZoom(0.45f);

        // Initialize command handler of App
        _commandHandler = _serviceProvider.GetRequiredKeyedService<ICommandHandler>(CommandHandlerServiceKey.App);
        ConfigureCommandActions();

        // Initialize AppState
        _appState = _serviceProvider.GetRequiredService<AppState>();
        _appState.FpsOverlayVisible = true;
        _appState.SpaceBorderVisible = false;
        _appState.PartitioningGridVisible = false;

        // Initialize WorldCursor
        _worldCursor = _serviceProvider.GetRequiredService<WorldCursor>();

        // Initialize MouseToolInvoker
        _mouseToolInvoker = _serviceProvider.GetRequiredService<MouseToolInvoker>();

        // Initialize control window
        _controlWindowView = _serviceProvider.GetRequiredService<ControlWindowView>();
        _controlWindowView.WindowSize = new NumVector2(500, GraphicsDevice.Viewport.Height - 5);
        _controlWindowView.WindowPosition = new NumVector2(GraphicsDevice.Viewport.Width - _controlWindowView.WindowSize.X, 0);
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

        // Update camera
        _camera.Update(gameTime, Input.Mouse);

        // Update world cursor after camera
        _worldCursor.Update(Input.Mouse);

        // Handle mouse events
        ImGuiIOPtr io = ImGui.GetIO();
        if (!io.WantCaptureMouse)
        {
            _camera.UpdateMouseOperations(Input.Mouse);
            _mouseToolInvoker.Update(Input.Mouse);
        }

        // Update fps
        _fpsOverlay.Update(gameTime);

        // Update simulation
        _space.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

        // Fix the TargetParticleType of mouse tool when the number of particle types were changed
        if (_particleTypeNumberChangedFlag)
        {
            int maxParticleTypeId = _space.ParticleTypes.Count - 1;
            if (_mouseToolInvoker.TargetParticleType > maxParticleTypeId)
            {
                _mouseToolInvoker.TargetParticleType = maxParticleTypeId;
            }
            if (_mouseToolInvoker.ParticleTypeBrushTool.FilterParticleType > maxParticleTypeId)
            {
                _mouseToolInvoker.ParticleTypeBrushTool.FilterParticleType = maxParticleTypeId;
            }
            _particleTypeNumberChangedFlag = false;
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        /* Main drawing logics */
        GraphicsDevice.Clear(Color.Black);

        // Draw particles
        ShapeBatch.Begin(view: _camera.GetTransformMatrix());
        if (_appState.PartitioningGridVisible) { DrawPartitioningGrid(); }
        if (_appState.SpaceBorderVisible) { DrawSpaceBorder(); }
        foreach (Particle p in _particles)
        {
            ShapeBatch.FillCircle(p.Position, _particleDrawRadius, _particleTypes[p.TypeId]);
        }
        if (_mouseToolInvoker.IsToolActive)
        {
            ShapeBatch.BorderCircle(
                _worldCursor.Position,
                _mouseToolInvoker.EffectRadius,
                _mouseToolInvoker.IsToolApplicable ? Color.White : Color.Red);
        }
        ShapeBatch.End();

        // Draw fps overlay
        SpriteBatch.Begin();
        if (_appState.FpsOverlayVisible)
        {
            _fpsOverlay.Draw(SpriteBatch, _defaultFont);
        }
        SpriteBatch.End();

        // Draw gui
        GuiRenderer.BeforeLayout(gameTime);
        _controlWindowView.Render();
        GuiRenderer.AfterLayout();

        base.Draw(gameTime);
    }

    private void DrawSpaceBorder()
    {
        float thickness = 2 * _spaceBorderPathRadius;

        // TopLeft -> TopRight -> BottomRight -> BottomLeft -> TopLeft
        ShapeBatch.BeginFillPath(_spaceBorderPathRadius, _spaceBorderColor);
        ShapeBatch.PathTo(new Vector2(-thickness, -thickness));
        ShapeBatch.PathTo(new Vector2(_space.Width + thickness, -thickness));
        ShapeBatch.PathTo(new Vector2(_space.Width + thickness, _space.Height + thickness));
        ShapeBatch.PathTo(new Vector2(-thickness, _space.Height + thickness));
        ShapeBatch.ClosePath();
    }

    private void DrawPartitioningGrid()
    {
        float cellSize = _space.UniformGrid.CellSize;
        float xGridSize = cellSize * _space.UniformGrid.XCellCount;
        float yGridSize = cellSize * _space.UniformGrid.YCellCount;
        float x, y;

        for (int row = 0; row < _space.UniformGrid.YCellCount + 1; row++)
        {
            y = row * cellSize;
            ShapeBatch.FillLine(
                new Vector2(0, y), new Vector2(xGridSize, y), _partitioningGridPathRadius, _partitioningGridColor);
        }

        for (int col = 0; col < _space.UniformGrid.XCellCount + 1; col++)
        {
            x = col * cellSize;
            ShapeBatch.FillLine(
                new Vector2(x, 0), new Vector2(x, yGridSize), _partitioningGridPathRadius, _partitioningGridColor);
        }
    }
}
