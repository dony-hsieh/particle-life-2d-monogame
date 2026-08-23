using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.DesktopGL.Gui.Views;

public class ControlWindowView : IGuiView
{
    private readonly ControlWindowPresenter _presenter;
    private readonly SimulationSettingView _simulationSettingView;
    private readonly ParticleSettingView _particleSettingView;
    private readonly AttractionFactorTableView _attractionFactorTableView;
    private readonly MinRadiusTableView _minRadiusTableView;
    private readonly MaxRadiusTableView _maxRadiusTableView;
    private readonly DensityWeightTableView _densityWeightTableView;

    private bool _fpsVisible;

    public string WindowTitle { get; set; } = "Control Panel";
    public NumVector2 WindowPosition { get; set; } = new NumVector2(400, 800);
    public NumVector2 WindowSize { get; set; } = new NumVector2(10, 40);

    public ControlWindowView(ControlWindowPresenter presenter,
                             SimulationSettingView simulationSettingView,
                             ParticleSettingView particleSettingView,
                             AttractionFactorTableView attractionFactorTableView,
                             MinRadiusTableView minRadiusTableView,
                             MaxRadiusTableView maxRadiusTableView,
                             DensityWeightTableView densityWeightTableView)
    {
        _presenter = presenter;
        _simulationSettingView = simulationSettingView;
        _particleSettingView = particleSettingView;
        _attractionFactorTableView = attractionFactorTableView;
        _minRadiusTableView = minRadiusTableView;
        _maxRadiusTableView = maxRadiusTableView;
        _densityWeightTableView = densityWeightTableView;

        _attractionFactorTableView.SliderLabel = "Attraction Factor";
        _attractionFactorTableView.TableSize = new NumVector2(300, 300);
        _minRadiusTableView.SliderLabel = "Min. Interaction Radius";
        _minRadiusTableView.TableSize = new NumVector2(300, 300);
        _maxRadiusTableView.SliderLabel = "Max. Interaction Radius";
        _maxRadiusTableView.TableSize = new NumVector2(300, 300);
        _densityWeightTableView.SliderLabel = "Density Weight";
        _densityWeightTableView.TableSize = new NumVector2(300, 300);
    }

    public void Render()
    {
        _fpsVisible = _presenter.FpsVisible;

        ImGui.SetNextWindowPos(WindowPosition, ImGuiCond.Once);
        ImGui.SetNextWindowSize(WindowSize, ImGuiCond.Once);

        ImGui.Begin(WindowTitle);

        // Display settings
        if (ImGui.CollapsingHeader("Display Settings"))
        {
            // Option of visibility of FPS overlay
            if (ImGui.Checkbox("Show FPS", ref _fpsVisible))
            {
                _presenter.SetFpsVisible(_fpsVisible);
            }
            ImGui.Spacing();

            // Reset camera viewport
            if (ImGui.Button("Reset Camera"))
            {
                _presenter.ResetCameraViewport();
            }
        }
        ImGui.Spacing();

        // Simulation settings
        if (ImGui.CollapsingHeader("Simulation Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            _simulationSettingView.Render();
        }
        ImGui.Spacing();

        // Particle settings
        if (ImGui.CollapsingHeader("Particle Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            _particleSettingView.Render();
        }
        ImGui.Spacing();

        // Rule table settings (attraction factor, interaction radius)
        if (ImGui.CollapsingHeader("Rule Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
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

        if (ImGui.CollapsingHeader("Density Regulation"))
        {
            _densityWeightTableView.Render();
        }
        ImGui.Spacing();

        ImGui.End();
    }
}
