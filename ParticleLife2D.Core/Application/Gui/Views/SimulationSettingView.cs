using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Extensions;
using Icon = ParticleLife2D.Core.Application.Gui.MaterialSymbolsSharpFont;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.Core.Application.Gui.Views;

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

    public bool Render()
    {
        GetCurrentStates();

        bool settingChanged = false;
        NumVector2 framePadding = ImGui.GetStyle().FramePadding;
        NumVector2 ctrlBtnTextSize = ImGui.CalcTextSize($"Pause{(char)Icon.Pause}");
        NumVector2 ctrlBtnSize = new(
            ctrlBtnTextSize.X + 4 * framePadding.X,
            2 * ctrlBtnTextSize.Y + 4 * framePadding.Y);

        // Play & pause button
        if (ImGui.Button(_simulationPlaying ? $"Pause{(char)Icon.Pause}" : $"Play{(char)Icon.PlayArrow}", ctrlBtnSize))
        {
            _simulationPlaying = !_simulationPlaying;
            settingChanged = true;
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

        // Step button
        ImGui.SameLine();
        ImGui.BeginDisabled(_simulationPlaying);
        if (ImGui.Button($"Step{(char)Icon.SkipNext}", ctrlBtnSize))
        {
            _presenter.RequestManualSimulationSteps(_manualSimulationSteps);
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.Spacing();
        // Option of the speed of manual simulation step
        ImGui.SliderInt("Manual Step Speed", ref _manualSimulationSteps, 1, 5, "%dx", ImGuiSliderFlags.NoInput);
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.EndDisabled();

        // Option of time step factor
        settingChanged = ImGui.SliderFloat("Time Step", ref _timeStepFactor, 0.0f, 60.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

        // Option of repulsion factor
        settingChanged = ImGui.SliderFloat("Repulsion", ref _repulsionFactor, 0.0f, 10.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

        // Option of friction factor
        settingChanged = ImGui.SliderFloat("Velocity Decay", ref _velocityDecayRatio, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

        // Option of wrapped boundary
        settingChanged = ImGui.Checkbox("Wrapped Boundary", ref _wrappedBoundary) || settingChanged;
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

        if (settingChanged)
        {
            _presenter.ChangeSimulationSettings(
                _simulationPlaying,
                _wrappedBoundary,
                _timeStepFactor,
                _repulsionFactor,
                _velocityDecayRatio);
        }

        return false;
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
