using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;

namespace ParticleLife2D.DesktopGL.Gui.Views;

public class SimulationSettingView : IGuiView
{
    private readonly SimulationSettingPresenter _presenter;

    private bool _simulationPlaying;
    private bool _wrappedBoundary;
    private float _timeStepFactor;
    private float _repulsionFactor;
    private float _velocityDecayRatio;

    public SimulationSettingView(SimulationSettingPresenter presenter)
    {
        _presenter = presenter;
    }

    public void Render()
    {
        GetCurrentStates();

        bool settingChanged = false;

        // Play & pause buttons
        ImGui.BeginDisabled(_simulationPlaying);
        if (ImGui.Button("Play >"))
        {
            _simulationPlaying = true;
            settingChanged = true;
        }
        ImGui.EndDisabled();
        ImGui.SameLine();
        ImGui.BeginDisabled(!_simulationPlaying);
        if (ImGui.Button("Pause ||"))
        {
            _simulationPlaying = false;
            settingChanged = true;
        }
        ImGui.EndDisabled();

        // Option of time step factor
        if (ImGui.SliderFloat("Time Step", ref _timeStepFactor, 1.0f, 60.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp))
        {
            settingChanged = true;
        }

        // Option of repulsion factor
        if (ImGui.SliderFloat("Repulsion", ref _repulsionFactor, 0.0f, 10.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp))
        {
            settingChanged = true;
        }

        // Option of friction factor
        if (ImGui.SliderFloat("Velocity Decay", ref _velocityDecayRatio, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp))
        {
            settingChanged = true;
        }

        // Option of wrapped boundary
        if (ImGui.Checkbox("Wrapped Boundary", ref _wrappedBoundary))
        {
            settingChanged = true;
        }

        if (settingChanged)
        {
            _presenter.ChangeSimulationSettings(new SimulationSettingChange()
            {
                SimulationPlaying = _simulationPlaying,
                WrappedBoundary = _wrappedBoundary,
                TimeStepFactor = _timeStepFactor,
                RepulsionFactor = _repulsionFactor,
                VelocityDecayRatio = _velocityDecayRatio
            });
        }
    }

    private void GetCurrentStates()
    {
        _simulationPlaying = _presenter.SimulationPlaying;
        _wrappedBoundary = _presenter.SpaceWrappedBoundary;
        _timeStepFactor = _presenter.TimeStepFactor;
        _repulsionFactor = _presenter.RepulsionFactor;
        _velocityDecayRatio = _presenter.VelocityDecayRatio;
    }
}
