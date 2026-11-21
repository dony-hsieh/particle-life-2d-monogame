using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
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

    public string WindowTitle { get; set; } = "Control Panel";
    public NumVector2 WindowPosition { get; set; } = new NumVector2(0);
    public NumVector2 WindowSize { get; set; } = new NumVector2(300);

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

        ImGui.SetNextWindowPos(WindowPosition, ImGuiCond.Once);
        ImGui.SetNextWindowSize(WindowSize, ImGuiCond.Once);
        ImGui.SetNextWindowSizeConstraints(new NumVector2(300), new NumVector2(ImGui.GETFLTMAX()));

        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.MenuBar
            | ImGuiWindowFlags.HorizontalScrollbar
            | ImGuiWindowFlags.NoResize
            | ImGuiWindowFlags.NoMove;
        ImGui.Begin(WindowTitle, windowFlags);

        // Menu bar
        if (ImGui.BeginMenuBar())
        {
            if (ImGui.BeginMenu("File"))
            {
                if (ImGui.MenuItem("Load Snapshot"))
                {
                    _snapshotZipLoaderView.RequestOpen();
                }
                if (ImGui.MenuItem("Save Snapshot"))
                {
                    _snapshotZipSaverView.RequestOpen();
                }
                ImGui.Separator();
                if (ImGui.MenuItem("Exit"))
                {
                    _presenter.RequestExitingApplication();
                }

                ImGui.EndMenu();
            }

            if (ImGui.BeginMenu("View"))
            {
                if (ImGui.MenuItem("Show Wrold Border", _spaceBorderVisible))
                {
                    _presenter.ChangeSpaceBorderVisible(!_spaceBorderVisible);
                }
                if (ImGui.MenuItem("Show Partitioning Grid", _partitioningGridVisible))
                {
                    _presenter.ChangePartitioningGridVisible(!_partitioningGridVisible);
                }

                ImGui.EndMenu();
            }

            if (ImGui.BeginMenu("Help"))
            {
                if (ImGui.MenuItem("About"))
                {
                    _aboutView.Open();
                }

                ImGui.EndMenu();
            }

            ImGui.EndMenuBar();
        }

        // Simulation settings
        if (ImGui.CollapsingHeader("Simulation Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            ImGui.Spacing();
            _simulationSettingView.Render();
        }
        ImGui.Spacing();

        // Mouse tool settings
        if (ImGui.CollapsingHeader("Mouse Tool", ImGuiTreeNodeFlags.DefaultOpen))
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
        if (ImGui.CollapsingHeader("Rule Settings"))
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

        ImGui.End();

        return false;
    }

    private void GetCurrentStates()
    {
        _spaceBorderVisible = _presenter.SpaceBorderVisible;
        _partitioningGridVisible = _presenter.PartitioningGridVisible;
    }
}
