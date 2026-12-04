using Apos.Shapes;
using Hexa.NET.ImGui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ParticleLife2D.Core.Application.Gui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Application.Gui.Views;
using ParticleLife2D.Core.Application.SnapshotTools;
using ParticleLife2D.Core.Application.SnapshotTools.Results;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.FileIO;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.MonoGameCore.Gui;
using ParticleLife2D.Core.MouseTool;
using ParticleLife2D.Core.Simulation;
using ParticleLife2D.Core.Simulation.Types;
using Serilog;
using System;
using System.IO;
using NumVector2 = System.Numerics.Vector2;
using XnaVector2 = Microsoft.Xna.Framework.Vector2;

namespace ParticleLife2D.Core.Application;

public class App : GameCore
{
    private AppDataPaths AppDataPaths { get; set; }
    private IServiceProvider _serviceProvider;
    private ILogger<App> _logger;

    // Drawing parameters
    private readonly float _particleDrawRadius = 2.5f;
    private readonly float _spaceBorderPathRadius = 2.5f;
    private readonly float _partitioningGridPathRadius = 1.0f;
    private readonly Color _spaceBorderColor = new(71, 198, 7, 200);
    private readonly Color _partitioningGridColor = new(71, 198, 7, 100);

    // Simulation objects
    private Space _space;

    // Core objects
    private ICommandHandler _commandHandler;
    private AppState _appState;
    private FpsCounter _fpsCounter;
    private Camera2D _camera;
    private WorldCursor _worldCursor;
    private MouseToolInvoker _mouseToolInvoker;
    private SnapshotZipPreview _snapshotZipPreview;
    private SnapshotZipLister _snapshotZipLister;
    private SnapshotZipLoader _snapshotZipLoader;
    private SnapshotZipSaver _snapshotZipSaver;
    private SnapshotIOState _snapshotIOState;

    // Gui objects
    private ControlWindowView _controlWindowView;

    public App() : base("Particle Life 2D")
    {

    }

    private void ConfigureServices(IServiceCollection services)
    {
        // AppDataPaths
        services.AddSingleton<IAppDataPaths>(AppDataPaths);

        // GraphicsDevice
        services.AddSingleton(GraphicsDevice);

        // Memory cache (Singleton)
        services.AddMemoryCache(options =>
        {
            options.SizeLimit = 64;
        });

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

        // Space
        services.AddSingleton(provider =>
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

        // FpsCounter
        services.AddSingleton(provider => new FpsCounter(1));
        services.AddSingleton<IFpsCounter, FpsCounter>(
            provider => provider.GetRequiredService<FpsCounter>());

        // Camera2D
        services.AddSingleton(provider => new Camera2D(
            graphicsDevice: provider.GetRequiredService<GraphicsDevice>(),
            minZoom: 0.1f,
            maxZoom: 10.0f));
        services.AddSingleton<ICamera2D>(provider => provider.GetRequiredService<Camera2D>());

        // World cursor
        services.AddSingleton<WorldCursor>();
        services.AddSingleton<IWorldCursor, WorldCursor>(
            provider => provider.GetRequiredService<WorldCursor>());

        // Mouse tool invoker
        services.AddSingleton<MouseToolInvoker>();
        services.AddSingleton<IMouseToolInvoker, MouseToolInvoker>(
            provider => provider.GetRequiredService<MouseToolInvoker>());

        // File IO
        services.AddTransient<CsvFileTool>();
        services.AddTransient<JsonFileTool>();
        services.AddTransient<SnapshotZipFileTool>();
        services.AddSingleton<SnapshotZipPreview>();
        services.AddSingleton<SnapshotZipLister>();
        services.AddSingleton<SnapshotZipLoader>();
        services.AddSingleton<SnapshotZipSaver>();

        // AppState
        services.AddSingleton<AppState>();
        services.AddSingleton<IAppState, AppState>(
            provider => provider.GetRequiredService<AppState>());

        // Snapshot IO state
        services.AddSingleton<SnapshotIOState>();
        services.AddSingleton<ISnapshotIOState, SnapshotIOState>(
            provider => provider.GetRequiredService<SnapshotIOState>());

        // Gui misc.
        services.AddTransient<ParticleTypePopupPickerViewFactory>();
        services.AddTransient<SnapshotZipIOViewFactory>();

        // Gui presenters
        services.AddTransient<ControlWindowPresenter>();
        services.AddTransient<SimulationSettingPresenter>();
        services.AddTransient<ParticleSettingPresenter>();
        services.AddTransient<AttractionFactorTablePresenter>();
        services.AddTransient<MinRadiusTablePresenter>();
        services.AddTransient<MaxRadiusTablePresenter>();
        services.AddTransient<DensityWeightTablePresenter>();
        services.AddTransient<MouseToolPresenter>();
        services.AddTransient<CameraSettingPresenter>();
        services.AddTransient<InfoOverlayPresenter>();

        // Gui views
        services.AddTransient<ControlWindowView>();
        services.AddTransient<SimulationSettingView>();
        services.AddTransient<ParticleSettingView>();
        services.AddTransient<AttractionFactorTableView>();
        services.AddTransient<MinRadiusTableView>();
        services.AddTransient<MaxRadiusTableView>();
        services.AddTransient<DensityWeightTableView>();
        services.AddTransient<MouseToolView>();
        services.AddTransient<CameraSettingView>();
        services.AddTransient<InfoOverlayView>();
        services.AddTransient<AboutView>();
    }

    private void ConfigureLogger(IServiceCollection services)
    {
        string template = "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message:lj}{NewLine}{Exception}";

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                path: Path.Combine(AppDataPaths.LogDirectory, "log-.txt"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                outputTemplate: template)
            .CreateLogger();

        services.AddLogging(builder => builder.AddSerilog(dispose: true));
    }

    private void ConfigureCommandActions()
    {
        _commandHandler.AddCommandAction<ExitApplicationCommand>(
            command => Exit());

        _commandHandler.AddCommandAction<ChangeSpaceBorderVisibleCommand>(
            command => _appState.SpaceBorderVisible = command.Visible);

        _commandHandler.AddCommandAction<ChangePartitioningGridVisibleCommand>(
            command => _appState.PartitioningGridVisible = command.Visible);

        _commandHandler.AddCommandAction<ResetCameraViewportCommand>(
            command =>
            {
                _camera.SetHardPosition(new XnaVector2(_space.Width * 0.5f, _space.Height * 0.5f));
                _camera.SetHardZoom(0.45f);
            });

        _commandHandler.AddCommandAction<ResetCameraSettingsCommand>(
            command => _camera.ResetSettings());

        _commandHandler.AddCommandAction<ChangeCameraSettingsCommand>(
            command =>
            {
                _camera.ZoomSensitivity = command.ZoomSensitivity;
                _camera.ZoomSmoothness = command.ZoomSmoothness;
                _camera.PanningSmoothness = command.PanningSmoothness;
            });

        _commandHandler.AddCommandAction<ChangeActiveMouseToolCommand>(
            command => _mouseToolInvoker.SetActiveTool(command.MouseToolType));

        _commandHandler.AddCommandAction<LoadSnapshotZipCommand>(LoadSnapshotZip);

        _commandHandler.AddCommandAction<SaveSnapshotZipCommand>(SaveSnapshotZip);

        _commandHandler.AddCommandAction<ListSnapshotFileInfosCommand>(
            command => _snapshotZipLister.RequestListingFiles(AppDataPaths.SnapshotDirectory));

        _commandHandler.AddCommandAction<LoadSnapshotPreviewCommand>(
            command => _snapshotZipPreview.RequestPreview(command.Filepath));

        _commandHandler.AddCommandAction<SnapshotZipLoaderModalClosed>(
            command => _snapshotIOState.ResetLoadingWorkState());

        _commandHandler.AddCommandAction<SnapshotZipSaverModalClosed>(
            command => _snapshotIOState.ResetSavingWorkState());
    }

    private void ConfigureImGui()
    {
        ImGuiIOPtr io = ImGui.GetIO();
        ImGuiStylePtr style = ImGui.GetStyle();

        unsafe
        {
            // Disable the outputs of ImGui ini file and log file
            io.IniFilename = null;
            io.LogFilename = null;
        }

        // Enable keyboard navigation
        io.ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;

        // Global styles
        style.WindowTitleAlign = new NumVector2(0.5f, 0.5f);
        style.FrameRounding = 5.0f;
        style.GrabRounding = 5.0f;
        style.ScrollbarSize = 18.0f;

        style.Colors[(int)ImGuiCol.FrameBg] = ImGui.ColorConvertU32ToFloat4(0x8A615435);
        style.Colors[(int)ImGuiCol.FrameBgHovered] = ImGui.ColorConvertU32ToFloat4(0x66615435);
        style.Colors[(int)ImGuiCol.FrameBgActive] = ImGui.ColorConvertU32ToFloat4(0xAB615435);
        style.Colors[(int)ImGuiCol.Header] = ImGui.ColorConvertU32ToFloat4(0x503A7BE6);
        style.Colors[(int)ImGuiCol.HeaderHovered] = ImGui.ColorConvertU32ToFloat4(0xCC2B5AAB);
        style.Colors[(int)ImGuiCol.HeaderActive] = ImGui.ColorConvertU32ToFloat4(0xFF2B5AAB);
        style.Colors[(int)ImGuiCol.TitleBg] = ImGui.ColorConvertU32ToFloat4(0xFF52472D);
        style.Colors[(int)ImGuiCol.TitleBgActive] = ImGui.ColorConvertU32ToFloat4(0xFF2B5AAB);
        style.Colors[(int)ImGuiCol.Button] = ImGui.ColorConvertU32ToFloat4(0x6618E600);
        style.Colors[(int)ImGuiCol.ButtonHovered] = ImGui.ColorConvertU32ToFloat4(0xFF0D8700);
        style.Colors[(int)ImGuiCol.ButtonActive] = ImGui.ColorConvertU32ToFloat4(0xFF6A874D);
        style.Colors[(int)ImGuiCol.SliderGrab] = ImGui.ColorConvertU32ToFloat4(0xFF126408);
        style.Colors[(int)ImGuiCol.SliderGrabActive] = ImGui.ColorConvertU32ToFloat4(0xFF6A874D);
        style.Colors[(int)ImGuiCol.Tab] = ImGui.ColorConvertU32ToFloat4(0xDC52472D);
        style.Colors[(int)ImGuiCol.TabHovered] = ImGui.ColorConvertU32ToFloat4(0xCCD29400);
        style.Colors[(int)ImGuiCol.TabSelected] = ImGui.ColorConvertU32ToFloat4(0xDC786841);
    }

    protected override void Initialize()
    {
        /*
         * This method (GameCore.Initialize()) must be called first,
         * because there are properties in superclass which must be initialized beforehand.
         */
        base.Initialize();

        /* Main initialization logics */

        // Ensure to initialize AppDataPaths before ServiceProvider built
        AppDataPaths = new AppDataPaths();
        Directory.CreateDirectory(AppDataPaths.SnapshotDirectory);
        Directory.CreateDirectory(AppDataPaths.LogDirectory);

        // Initialize service provider
        var services = new ServiceCollection();
        ConfigureServices(services);
        ConfigureLogger(services);
        _serviceProvider = services.BuildServiceProvider();

        // Set global unhandled exception logging
        _logger = _serviceProvider.GetRequiredService<ILogger<App>>();
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            _logger.LogError((Exception)e.ExceptionObject, "An unhandled exception was caught.");
        };

        ConfigureImGui();

        // Initialize simulation
        _space = _serviceProvider.GetRequiredService<Space>();

        // Initialize FpsCounter
        _fpsCounter = _serviceProvider.GetRequiredService<FpsCounter>();

        // Initialize Camera2D
        _camera = _serviceProvider.GetRequiredService<Camera2D>();
        _camera.SetHardPosition(new XnaVector2(_space.Width * 0.5f, _space.Height * 0.5f));
        _camera.SetHardZoom(0.45f);

        // Initialize command handler of App
        _commandHandler = _serviceProvider.GetRequiredKeyedService<ICommandHandler>(CommandHandlerServiceKey.App);
        ConfigureCommandActions();

        // Initialize WorldCursor
        _worldCursor = _serviceProvider.GetRequiredService<WorldCursor>();

        // Initialize MouseToolInvoker
        _mouseToolInvoker = _serviceProvider.GetRequiredService<MouseToolInvoker>();

        // FIle IO
        _snapshotZipPreview = _serviceProvider.GetRequiredService<SnapshotZipPreview>();
        _snapshotZipLister = _serviceProvider.GetRequiredService<SnapshotZipLister>();
        _snapshotZipLoader = _serviceProvider.GetRequiredService<SnapshotZipLoader>();
        _snapshotZipSaver = _serviceProvider.GetRequiredService<SnapshotZipSaver>();

        // Initialize AppState
        _appState = _serviceProvider.GetRequiredService<AppState>();

        // Snapshot IO state
        _snapshotIOState = _serviceProvider.GetRequiredService<SnapshotIOState>();

        // Initialize control window
        _controlWindowView = _serviceProvider.GetRequiredService<ControlWindowView>();
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        // Load fonts to ImGui
        unsafe
        {
            ImGuiIOPtr io = ImGui.GetIO();

            // The glyphs of merged font will be looked up in the order that being loaded.
            ImFontConfigPtr cjkFontConfig = ImGui.ImFontConfig();
            cjkFontConfig.MergeMode = true;
            cjkFontConfig.PixelSnapH = true;
            cjkFontConfig.SizePixels = 22.0f;

            ImFontConfigPtr iconFontConfig = ImGui.ImFontConfig();
            iconFontConfig.MergeMode = true;
            iconFontConfig.PixelSnapH = true;
            iconFontConfig.SizePixels = 24.0f;
            iconFontConfig.GlyphOffset = new NumVector2(0, 4);

            // Main font
            io.Fonts.AddFontFromFileTTF(
                Path.Combine(Content.RootDirectory, "Fonts/NotoSans/NotoSans-Medium.ttf"),
                21.0f);

            // CJK fonts (TC, SC, HK, JP, KR)
            io.Fonts.AddFontFromFileTTF(
                Path.Combine(Content.RootDirectory, "Fonts/NotoSans/NotoSansHK-Medium.ttf"),
                cjkFontConfig);
            io.Fonts.AddFontFromFileTTF(
                Path.Combine(Content.RootDirectory, "Fonts/NotoSans/NotoSansJP-Medium.ttf"),
                cjkFontConfig);
            io.Fonts.AddFontFromFileTTF(
                Path.Combine(Content.RootDirectory, "Fonts/NotoSans/NotoSansKR-Medium.ttf"),
                cjkFontConfig);
            io.Fonts.AddFontFromFileTTF(
                Path.Combine(Content.RootDirectory, "Fonts/NotoSans/NotoSansSC-Medium.ttf"),
                cjkFontConfig);
            io.Fonts.AddFontFromFileTTF(
                Path.Combine(Content.RootDirectory, "Fonts/NotoSans/NotoSansTC-Medium.ttf"),
                cjkFontConfig);

            // Icon font
            io.Fonts.AddFontFromFileTTF(
                Path.Combine(Content.RootDirectory, "Fonts/MaterialSymbols/MaterialSymbolsSharp_static.ttf"),
                iconFontConfig);

            // Must free the ImFontConfig object
            cjkFontConfig.Destroy();
            iconFontConfig.Destroy();
        }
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

        // Check the status of FileIO works
        _snapshotZipLister.Update();
        _snapshotZipPreview.Update();
        if (_snapshotZipLoader.Update())
        {
            OnSnapshotZipLoaded();
        }
        if (_snapshotZipSaver.Update())
        {
            OnSnapshotZipSaved();
        }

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
        _fpsCounter.Update(gameTime);

        // Update simulation
        _space.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        /* Main drawing logics */

        GraphicsDevice.Clear(Color.Black);

        // Begin ShapeBatch with camera view
        // ========================================================================================
        ShapeBatch.Begin(view: _camera.GetTransformMatrix());

        // Draw partitioning grid
        if (_appState.PartitioningGridVisible)
        {
            DrawPartitioningGrid();
        }

        // Draw space border
        if (_appState.SpaceBorderVisible)
        {
            DrawSpaceBorder();
        }

        // Draw particles
        foreach (Particle p in _space.Particles)
        {
            ShapeBatch.FillCircle(p.Position, _particleDrawRadius, _space.ParticleTypes[p.TypeId]);
        }

        // Draw mouse tool cursor
        if (_mouseToolInvoker.IsToolActive)
        {
            ShapeBatch.BorderCircle(
                _worldCursor.Position,
                _mouseToolInvoker.EffectRadius,
                _mouseToolInvoker.IsToolApplicable ? Color.White : Color.Red);
        }

        ShapeBatch.End();
        // ========================================================================================
        // End ShapeBatch with camera view

        // Draw gui
        GuiRenderer.BeforeLayout(gameTime);
        _controlWindowView.Render();
        UpdateMouseCursor();
        GuiRenderer.AfterLayout();

        base.Draw(gameTime);
    }

    private void DrawSpaceBorder()
    {
        float thickness = 2 * _spaceBorderPathRadius;

        // TopLeft -> TopRight -> BottomRight -> BottomLeft -> TopLeft
        ShapeBatch.BeginFillPath(_spaceBorderPathRadius, _spaceBorderColor);
        ShapeBatch.PathTo(new XnaVector2(-thickness, -thickness));
        ShapeBatch.PathTo(new XnaVector2(_space.Width + thickness, -thickness));
        ShapeBatch.PathTo(new XnaVector2(_space.Width + thickness, _space.Height + thickness));
        ShapeBatch.PathTo(new XnaVector2(-thickness, _space.Height + thickness));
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
                new XnaVector2(0, y),
                new XnaVector2(xGridSize, y),
                _partitioningGridPathRadius,
                _partitioningGridColor);
        }

        for (int col = 0; col < _space.UniformGrid.XCellCount + 1; col++)
        {
            x = col * cellSize;
            ShapeBatch.FillLine(
                new XnaVector2(x, 0),
                new XnaVector2(x, yGridSize),
                _partitioningGridPathRadius,
                _partitioningGridColor);
        }
    }

    /// <summary>
    /// This method can only be invoked between <c>GuiRenderer.BeforeLayout()</c> and
    /// <c>GuiRenderer.AfterLayout()</c> methods.
    /// </summary>
    private void UpdateMouseCursor()
    {
        MouseCursor cursor = ImGui.GetMouseCursor() switch
        {
            ImGuiMouseCursor.Arrow => MouseCursor.Arrow,
            ImGuiMouseCursor.TextInput => MouseCursor.IBeam,
            ImGuiMouseCursor.ResizeAll => MouseCursor.SizeAll,
            ImGuiMouseCursor.ResizeNs => MouseCursor.SizeNS,
            ImGuiMouseCursor.ResizeEw => MouseCursor.SizeWE,
            ImGuiMouseCursor.ResizeNesw => MouseCursor.SizeNESW,
            ImGuiMouseCursor.ResizeNwse => MouseCursor.SizeNWSE,
            ImGuiMouseCursor.Hand => MouseCursor.Hand,
            ImGuiMouseCursor.Wait => MouseCursor.Wait,
            ImGuiMouseCursor.Progress => MouseCursor.WaitArrow,
            ImGuiMouseCursor.NotAllowed => MouseCursor.No,
            _ => MouseCursor.Arrow
        };

        Mouse.SetCursor(cursor);
    }

    private void LoadSnapshotZip(LoadSnapshotZipCommand command)
    {
        if (_snapshotZipLoader.CanLoadNextSnapshot)
        {
            if (_snapshotZipLoader.RequestLoading(command.Filepath))
            {
                _snapshotIOState.ResetLoadingWorkState(SnapshotIOWorkStatus.Running);
            }
        }
    }

    private void SaveSnapshotZip(SaveSnapshotZipCommand command)
    {
        if (_snapshotZipSaver.CanSaveNextSnapshot)
        {
            SnapshotModelConverter converter = new();
            ManifestJson manifest = new()
            {
                Version = "1",
                Name = command.SnapshotName,
                Description = command.SnapshotDescription,
                ContainedFilename = new ContainedFilenameJson()
                {
                    RuleParameter = command.ContainsRuleParameter ? "RuleParameter.json" : null,
                    SimulationSetting = command.ContainsSimulationSetting ? "SimulationSetting.json" : null,
                    ParticleSnapshot = command.ContainsParticleSnapshot ? "ParticleSnapshot.csv" : null
                }
            };
            SnapshotZip snapshot = converter.ToSnapshotZip(_space, manifest);

            // Ensure the snapshot directory exists
            Directory.CreateDirectory(AppDataPaths.SnapshotDirectory);

            string filepath = Path.Combine(AppDataPaths.SnapshotDirectory, manifest.Name + ".zip");
            if (_snapshotZipSaver.RequestSaving(snapshot, filepath))
            {
                _snapshotIOState.ResetSavingWorkState(SnapshotIOWorkStatus.Running);
            }
        }
    }

    private void OnSnapshotZipLoaded()
    {
        if (!_snapshotZipLoader.TryConsumeResult(out var result))
        {
            return;
        }

        if (!result.IsSuccess)
        {
            _snapshotIOState.LoadingWorkStatus = SnapshotIOWorkStatus.Failed;
            _snapshotIOState.LoadingError = result.Error;
            _snapshotIOState.ValidationErrors = null;
            return;
        }
        _snapshotIOState.LoadingError = null;

        SnapshotZip snapshotZip = result.Value!;
        SnapshotValidator validator = new();
        SnapshotModelConverter converter = new();

        /*
         * Assign fixed value bounds to AttractionFactors and DensityWeights rule tables.
         * Their value bounds are not allowed to be modified by user.
         */
        snapshotZip.RuleParameter?.AttractionFactors.LowerBound = -1.0f;
        snapshotZip.RuleParameter?.AttractionFactors.UpperBound = 1.0f;
        snapshotZip.RuleParameter?.DensityWeights.LowerBound = 0.0f;
        snapshotZip.RuleParameter?.DensityWeights.UpperBound = 1.0f;

        // Validate SnapshotZip
        SnapshotValidationResult vdResult = validator.Validate(snapshotZip);
        if (!vdResult.IsValid)
        {
            _snapshotIOState.LoadingWorkStatus = SnapshotIOWorkStatus.Failed;
            _snapshotIOState.ValidationErrors = vdResult.Errors;
            return;
        }
        else
        {
            _snapshotIOState.LoadingWorkStatus = SnapshotIOWorkStatus.Succeeded;
            _snapshotIOState.ValidationErrors = null;
        }

        // Apply to simulation
        SimSnapshot simSnapshot = converter.ToSimSnapshot(snapshotZip);
        _space.ApplySnapshot(simSnapshot); 
    }

    private void OnSnapshotZipSaved()
    {
        if (!_snapshotZipSaver.TryConsumeResult(out var result))
        {
            return;
        }

        if (!result.IsSuccess)
        {
            _snapshotIOState.SavingWorkStatus = SnapshotIOWorkStatus.Failed;
            _snapshotIOState.SavingError = result.Error;
            return;
        }

        _snapshotIOState.SavingWorkStatus = SnapshotIOWorkStatus.Succeeded;
        _snapshotIOState.SavingError = null;
    }
}
