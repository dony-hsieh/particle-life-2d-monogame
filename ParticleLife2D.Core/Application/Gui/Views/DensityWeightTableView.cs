using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Extensions;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class DensityWeightTableView : RuleTableViewBase
{
    private readonly DensityWeightTablePresenter _presenter;

    private float _minDensityThreshold;
    private float _maxDensityThreshold;

    public DensityWeightTableView(DensityWeightTablePresenter presenter) : base(presenter)
    {
        _presenter = presenter;
    }

    public override bool Render()
    {
        base.Render();

        // Reset button
        ImGui.SameLine();
        if (ImGui.Button("Reset"))
        {
            _presenter.ResetDensityWeights();
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.Spacing();

        ImGui.SeparatorText("Density Thresholds");

        // Threshold sliders
        bool thChanged = ImGui.SliderFloat(
            "Min. Density TH.",
            ref _minDensityThreshold,
            vMin: 0.0f,
            vMax: _maxDensityThreshold,
            format: "%.3f",
            flags: ImGuiSliderFlags.AlwaysClamp);
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        thChanged = ImGui.SliderFloat(
            "Max. Density TH.",
            ref _maxDensityThreshold,
            vMin: _minDensityThreshold,
            vMax: 300.0f,
            format: "%.3f",
            flags: ImGuiSliderFlags.AlwaysClamp) || thChanged;
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        if (thChanged)
        {
            _presenter.ChangeDensityThresholds(_minDensityThreshold, _maxDensityThreshold);
        }

        return false;
    }

    protected override void GetCurrentStates()
    {
        base.GetCurrentStates();

        _minDensityThreshold = _presenter.MinDensityThreshold;
        _maxDensityThreshold = _presenter.MaxDensityThreshold;
    }
}
