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
    private readonly SnapshotZipLoaderView _snapshotZipLoaderView;
    private readonly SnapshotZipSaverView _snapshotZipSaverView;

    private bool _fpsOverlayVisible;
    private bool _spaceBorderVisible;
    private bool _partitioningGridVisible;
    private float _cameraZoomSensitivity;
    private float _cameraZoomSmoothness;
    private float _cameraPanningSmoothness;

    public string WindowTitle { get; set; } = "Control Panel";
    public NumVector2 WindowPosition { get; set; } = new NumVector2(400, 800);
    public NumVector2 WindowSize { get; set; } = new NumVector2(10, 40);

    public ControlWindowView(ControlWindowPresenter presenter,
                             SimulationSettingView simulationSettingView,
                             ParticleSettingView particleSettingView,
                             AttractionFactorTableView attractionFactorTableView,
                             MinRadiusTableView minRadiusTableView,
                             MaxRadiusTableView maxRadiusTableView,
                             DensityWeightTableView densityWeightTableView,
                             MouseToolView mouseToolView,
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
        _snapshotZipLoaderView = snapshotZipIOViewFactory.CreateLoader("Load Snapshot##SnapshotZipLoader");
        _snapshotZipSaverView = snapshotZipIOViewFactory.CreateSaver("Save Snapshot##SnapshotZipSaver");

        _attractionFactorTableView.SliderLabel = "Attraction Factor";
        _minRadiusTableView.SliderLabel = "Min. Interaction Radius";
        _maxRadiusTableView.SliderLabel = "Max. Interaction Radius";
        _densityWeightTableView.SliderLabel = "Density Weight";
    }

    public bool Render()
    {
        GetCurrentStates();

        ImGui.SetNextWindowPos(WindowPosition, ImGuiCond.Always);
        ImGui.SetNextWindowSize(WindowSize, ImGuiCond.Always);

        ImGui.Begin(WindowTitle, ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.MenuBar);

        // Area of menu bar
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
                ImGui.EndMenu();
            }


            // Exit button
            NumVector2 buttonSize = new(45, 0);
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + ImGui.GetContentRegionAvail().X - buttonSize.X);
            if (ImGui.Button("Exit", buttonSize))
            {
                _presenter.RequestExitingApplication();
            }
            ImGui.SetItemTooltip("Exit");

            ImGui.EndMenuBar();
        }

        // SnapshotZip IO views
        _snapshotZipLoaderView.Render();
        _snapshotZipSaverView.Render();

        // Display settings
        if (ImGui.CollapsingHeader("Display Settings"))
        {
            ImGui.Spacing();

            // Option of visibility of FPS overlay
            if (ImGui.Checkbox("Show FPS", ref _fpsOverlayVisible))
            {
                _presenter.ChangeFpsOverlayVisible(_fpsOverlayVisible);
            }
            // Option of visibility of wrold border
            if (ImGui.Checkbox("Show Wrold Border", ref _spaceBorderVisible))
            {
                _presenter.ChangeSpaceBorderVisible(_spaceBorderVisible);
            }
            // Option of visibility of partitioning grid
            if (ImGui.Checkbox("Show Partitioning Grid", ref _partitioningGridVisible))
            {
                _presenter.ChangePartitioningGridVisible(_partitioningGridVisible);
            }
            ImGui.Spacing();

            ImGui.SeparatorText("Camera");

            // Reset camera viewport
            if (ImGui.Button("Reset Camera View"))
            {
                _presenter.ResetCameraViewport();
            }

            // Camera zoom sensitivity, zoom smoothness, and panning smoothness
            bool cmrChanged = ImGui.SliderFloat(
                "Zoom Sensitivity", ref _cameraZoomSensitivity, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp);
            cmrChanged = ImGui.SliderFloat(
                "Zoom Smoothness", ref _cameraZoomSmoothness, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp) || cmrChanged;
            cmrChanged = ImGui.SliderFloat(
                "Panning Smoothness", ref _cameraPanningSmoothness, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp) || cmrChanged;
            if (cmrChanged)
            {
                _presenter.ChangeCameraSettings(_cameraZoomSensitivity, _cameraZoomSmoothness, _cameraPanningSmoothness);
            }
        }
        ImGui.Spacing();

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

        if (ImGui.CollapsingHeader("Density Regulation Settings"))
        {
            ImGui.Spacing();
            _densityWeightTableView.Render();
        }
        ImGui.Spacing();

        ImGui.End();

        return false;
    }

    private void GetCurrentStates()
    {
        _fpsOverlayVisible = _presenter.FpsOverlayVisible;
        _spaceBorderVisible = _presenter.SpaceBorderVisible;
        _partitioningGridVisible = _presenter.PartitioningGridVisible;
        _cameraZoomSensitivity = _presenter.CameraZoomSensitivity;
        _cameraZoomSmoothness = _presenter.CameraZoomSmoothness;
        _cameraPanningSmoothness = _presenter.CameraPanningSmoothness;
    }
}
