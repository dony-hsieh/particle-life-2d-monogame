using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.DesktopGL.Gui.Views;

public class SimulationSettingView : IGuiView
{
    private readonly SimulationSettingPresenter _presenter;

    private bool _simulationPlaying;
    private bool _wrappedBoundary;
    private float _timeStepFactor;
    private float _repulsionFactor;
    private float _velocityDecayRatio;
    private int _manualSimulationSteps;

    public SimulationSettingView(SimulationSettingPresenter presenter)
    {
        _presenter = presenter;
        _manualSimulationSteps = 1;
    }

    public void Render()
    {
        GetCurrentStates();

        bool settingChanged = false;
        NumVector2 controlButtonSize = new(80, 0);

        // Play & pause button
        if (ImGui.Button(_simulationPlaying ? "Pause ||" : "Play >", controlButtonSize))
        {
            _simulationPlaying = !_simulationPlaying;
            settingChanged = true;
        }

        // Step button
        ImGui.SameLine();
        ImGui.BeginDisabled(_simulationPlaying);
        if (ImGui.Button("Step >|", controlButtonSize))
        {
            _presenter.RequestManualSimulationSteps(_manualSimulationSteps);
        }
        ImGui.Spacing();
        // Option of the speed of manual simulation step
        ImGui.SliderInt("Manual Step Speed", ref _manualSimulationSteps, 1, 5, "%dx", ImGuiSliderFlags.NoInput);
        ImGui.EndDisabled();

        // Option of time step factor
        settingChanged = ImGui.SliderFloat("Time Step", ref _timeStepFactor, 1.0f, 60.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;

        // Option of repulsion factor
        settingChanged = ImGui.SliderFloat("Repulsion", ref _repulsionFactor, 0.0f, 10.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;

        // Option of friction factor
        settingChanged = ImGui.SliderFloat("Velocity Decay", ref _velocityDecayRatio, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;

        // Option of wrapped boundary
        settingChanged = ImGui.Checkbox("Wrapped Boundary", ref _wrappedBoundary) || settingChanged;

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
