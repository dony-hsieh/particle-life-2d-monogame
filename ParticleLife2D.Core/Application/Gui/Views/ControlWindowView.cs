using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using Icon = ParticleLife2D.Core.Application.Gui.MaterialSymbolsSharpFont;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class ControlWindowView : IGuiView
{
    private readonly ControlWindowPresenter _presenter;
    private readonly SimulationSettingView _simulationSettingView;
    private readonly ParticleSettingView _particleSettingView;
    private readonly AttractionFactorTableView _attractionFactorTableView;
    private readonly MinRadiusTableView _minRadiusTableView;
    private readonly MaxRadiusTableView _maxRadiusTableView;
    private readonly DensityWeightTableView _densityWeightTableView;
    private readonly MouseToolView _mouseToolView;
    private readonly CameraSettingView _cameraSettingView;
    private readonly InfoOverlayView _infoOverlayView;
    private readonly AboutView _aboutView;
    private readonly SnapshotZipLoaderView _snapshotZipLoaderView;
    private readonly SnapshotZipSaverView _snapshotZipSaverView;

    private bool _spaceBorderVisible;
    private bool _partitioningGridVisible;
    private int _ugParallelBatchSize;

    private NumVector2 _windowPos;
    private NumVector2 _windowSize;
    private float _windowWidth;
    private bool _isWindowResizingH;

    public string WindowTitle { get; set; } = "Control Panel";

    public ControlWindowView(ControlWindowPresenter presenter,
                             SimulationSettingView simulationSettingView,
                             ParticleSettingView particleSettingView,
                             AttractionFactorTableView attractionFactorTableView,
                             MinRadiusTableView minRadiusTableView,
                             MaxRadiusTableView maxRadiusTableView,
                             DensityWeightTableView densityWeightTableView,
                             MouseToolView mouseToolView,
                             CameraSettingView cameraSettingView,
                             InfoOverlayView infoOverlayView,
                             AboutView aboutView,
                             SnapshotZipIOViewFactory snapshotZipIOViewFactory)
    {
        _presenter = presenter;
        _simulationSettingView = simulationSettingView;
        _particleSettingView = particleSettingView;
        _attractionFactorTableView = attractionFactorTableView;
        _minRadiusTableView = minRadiusTableView;
        _maxRadiusTableView = maxRadiusTableView;
        _densityWeightTableView = densityWeightTableView;
        _mouseToolView = mouseToolView;
        _cameraSettingView = cameraSettingView;
        _infoOverlayView = infoOverlayView;
        _aboutView = aboutView;
        _snapshotZipLoaderView = snapshotZipIOViewFactory.CreateLoader("Load Snapshot##SnapshotZipLoader");
        _snapshotZipSaverView = snapshotZipIOViewFactory.CreateSaver("Save Snapshot##SnapshotZipSaver");

        _attractionFactorTableView.SliderLabel = "Attraction Factor";
        _minRadiusTableView.SliderLabel = "Min. Interaction Radius";
        _maxRadiusTableView.SliderLabel = "Max. Interaction Radius";
        _densityWeightTableView.SliderLabel = "Density Weight";

        _infoOverlayView.OverlayWindowId = "InfoOverlayWindow";

        _windowWidth = 500;
        _spaceBorderVisible = false;
        _partitioningGridVisible = false;
        _isWindowResizingH = false;
    }

    public bool Render()
    {
        // SnapshotZip IO modal views
        _snapshotZipLoaderView.Render();
        _snapshotZipSaverView.Render();

        // Render info overlay window
        _infoOverlayView.RenderOverlayWindow();

        // Render about view
        _aboutView.Render();

        GetCurrentStates();

        NumVector2 viewport = ImGui.GetMainViewport().WorkSize;
        _windowPos = new NumVector2(viewport.X - _windowWidth, 0);
        _windowSize = new NumVector2(_windowWidth, viewport.Y);
        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoSavedSettings
            | ImGuiWindowFlags.HorizontalScrollbar
            | ImGuiWindowFlags.MenuBar
            | ImGuiWindowFlags.NoResize
            | ImGuiWindowFlags.NoMove;

        ImGui.SetNextWindowPos(_windowPos, ImGuiCond.Always);
        ImGui.SetNextWindowSize(_windowSize, ImGuiCond.Always);
        ImGui.SetNextWindowSizeConstraints(new NumVector2(300), new NumVector2(ImGui.GETFLTMAX()));

        ImGui.Begin(WindowTitle, windowFlags);

        RenderLeftResizingGrip();

        RenderMenuBar();

        // Simulation settings
        if (ImGui.CollapsingHeader("Simulation Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            ImGui.Spacing();
            _simulationSettingView.Render();
        }
        ImGui.Spacing();

        // Mouse tool settings
        if (ImGui.CollapsingHeader("Mouse Tool"))
        {
            ImGui.Spacing();
            _mouseToolView.Render();
        }
        ImGui.Spacing();

        // Particle settings
        if (ImGui.CollapsingHeader("Particle Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            ImGui.Spacing();
            _particleSettingView.Render();
        }
        ImGui.Spacing();

        // Rule table settings (attraction factor, interaction radius)
        if (ImGui.CollapsingHeader("Rule Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            ImGui.Spacing();
            if (ImGui.BeginTabBar("Tab"))
            {
                if (ImGui.BeginTabItem("Attraction"))
                {
                    _attractionFactorTableView.Render();
                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("Min. Radius"))
                {
                    _minRadiusTableView.Render();
                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("Max. Radius"))
                {
                    _maxRadiusTableView.Render();
                    ImGui.EndTabItem();
                }

                ImGui.EndTabBar();
            }
        }
        ImGui.Spacing();

        // Rule table settings (Density weight)
        if (ImGui.CollapsingHeader("Density Regulation Settings"))
        {
            ImGui.Spacing();
            _densityWeightTableView.Render();
        }
        ImGui.Spacing();

        // Camera settings
        if (ImGui.CollapsingHeader("Camera Settings"))
        {
            ImGui.Spacing();
            _cameraSettingView.Render();
        }
        ImGui.Spacing();

        // Info overlay settings
        if (ImGui.CollapsingHeader("Info Overlay Settings"))
        {
            ImGui.Spacing();
            _infoOverlayView.Render();
        }
        ImGui.Spacing();

        if (ImGui.CollapsingHeader("Misc. Settings"))
        {
            ImGui.Spacing();
            RenderMiscSettings();
        }
        ImGui.Spacing();

        ImGui.End();

        return false;
    }

    private void GetCurrentStates()
    {
        _spaceBorderVisible = _presenter.SpaceBorderVisible;
        _partitioningGridVisible = _presenter.PartitioningGridVisible;
        _ugParallelBatchSize = _presenter.UGParallelBatchSize;
    }

    private void RenderMenuBar()
    {
        if (ImGui.BeginMenuBar())
        {
            if (ImGui.BeginMenu("File"))
            {
                if (ImGui.MenuItem($"{(char)Icon.FileOpen} Load Snapshot"))
                {
                    _snapshotZipLoaderView.RequestOpen();
                }
                if (ImGui.MenuItem($"{(char)Icon.Save} Save Snapshot"))
                {
                    _snapshotZipSaverView.RequestOpen();
                }
                ImGui.Separator();
                if (ImGui.MenuItem($"{(char)Icon.Close} Exit"))
                {
                    _presenter.RequestExitingApplication();
                }

                ImGui.EndMenu();
            }

            if (ImGui.BeginMenu("View"))
            {
                if (ImGui.MenuItem($"{(char)Icon.VitalSigns} Show Info Overlay", _infoOverlayView.ShowOverlay))
                {
                    _infoOverlayView.ShowOverlay = !_infoOverlayView.ShowOverlay;
                }
                if (ImGui.MenuItem($"{(char)Icon.CheckBoxOutlineBlank} Show Wrold Border", _spaceBorderVisible))
                {
                    _presenter.ChangeSpaceBorderVisible(!_spaceBorderVisible);
                }
                if (ImGui.MenuItem($"{(char)Icon.Grid4x4} Show Partitioning Grid", _partitioningGridVisible))
                {
                    _presenter.ChangePartitioningGridVisible(!_partitioningGridVisible);
                }

                ImGui.EndMenu();
            }

            if (ImGui.BeginMenu("Help"))
            {
                if (ImGui.MenuItem($"{(char)Icon.Description} About", _aboutView.IsOpen))
                {
                    _aboutView.IsOpen = !_aboutView.IsOpen;
                }

                ImGui.EndMenu();
            }

            ImGui.EndMenuBar();
        }
    }

    private void RenderLeftResizingGrip()
    {
        NumVector2 gripBottomRight = new(_windowPos.X + 4, _windowPos.Y + _windowSize.Y);
        bool isGripHovered = ImGui.IsWindowHovered() && ImGui.IsMouseHoveringRect(_windowPos, gripBottomRight);

        // Check resizing status
        if (isGripHovered && ImGui.IsMouseClicked(ImGuiMouseButton.Left))
        {
            _isWindowResizingH = true;
        }
        if (!ImGui.IsMouseDown(ImGuiMouseButton.Left))
        {
            _isWindowResizingH = false;
        }

        // Draw grip line
        if (isGripHovered || _isWindowResizingH)
        {
            ImGuiStylePtr style = ImGui.GetStyle();
            uint gripColor = _isWindowResizingH
                ? ImGui.ColorConvertFloat4ToU32(style.Colors[(int)ImGuiCol.ResizeGripActive])
                : ImGui.ColorConvertFloat4ToU32(style.Colors[(int)ImGuiCol.ResizeGripHovered]);

            ImGui.SetMouseCursor(ImGuiMouseCursor.ResizeEw);
            ImGui.GetWindowDrawList().AddLine(
                new NumVector2(_windowPos.X + 1, _windowPos.Y),
                new NumVector2(_windowPos.X + 1, _windowPos.Y + _windowSize.Y),
                gripColor,
                2.0f);
        }

        // Change window width
        if (_isWindowResizingH)
        {
            float maxWidth = ImGui.GetMainViewport().WorkSize.X;
            _windowWidth -= ImGui.GetIO().MouseDelta.X;

            if (_windowWidth < 300.0f)
            {
                _windowWidth = 300.0f;
            }
            else if (_windowWidth > maxWidth)
            {
                _windowWidth = maxWidth;
            }
        }
    }

    private void RenderMiscSettings()
    {
        if (ImGui.Checkbox($"{(char)Icon.CheckBoxOutlineBlank} Show Wrold Border", ref _spaceBorderVisible))
        {
            _presenter.ChangeSpaceBorderVisible(_spaceBorderVisible);
        }

        if (ImGui.Checkbox($"{(char)Icon.Grid4x4} Show Partitioning Grid", ref _partitioningGridVisible))
        {
            _presenter.ChangePartitioningGridVisible(_partitioningGridVisible);
        }

        if (ImGui.SliderInt("UG Parallel Batch Size", ref _ugParallelBatchSize, 1, 32, ImGuiSliderFlags.AlwaysClamp))
        {
            _presenter.ChangeUGParallelBatchSize(_ugParallelBatchSize);
        }
        ImGui.SetItemTooltip(
            "[Uniform Grid Parallel Batch Size] - This is an experimental setting.\n"
            + "Usually, you don't need to adjust it, unless you encounter performance issues.");
    }
}
