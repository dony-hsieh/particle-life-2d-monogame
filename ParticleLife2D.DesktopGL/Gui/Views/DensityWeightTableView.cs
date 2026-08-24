using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Gui.Presenters;

namespace ParticleLife2D.DesktopGL.Gui.Views;

public class DensityWeightTableView : RuleTableViewBase
{
    private new readonly DensityWeightTablePresenter _presenter;

    private float _minDensityThreshold;
    private float _maxDensityThreshold;

    public DensityWeightTableView(DensityWeightTablePresenter presenter) : base(presenter)
    {
        _presenter = presenter;
    }

    public override void Render()
    {
        base.Render();

        bool thChanged = false;

        // Reset button
        ImGui.SameLine();
        if (ImGui.Button("Reset"))
        {
            _presenter.ResetDensityWeights();
        }
        ImGui.Spacing();

        ImGui.Separator();

        // Threshold sliders
        ImGui.Text("Density Thresholds");
        thChanged = ImGui.SliderFloat(
            "Min. Density TH.",
            ref _minDensityThreshold,
            vMin: 0.0f,
            vMax: _maxDensityThreshold,
            format: "%.3f",
            flags: ImGuiSliderFlags.AlwaysClamp) || thChanged;
        thChanged = ImGui.SliderFloat(
            "Max. Density TH.",
            ref _maxDensityThreshold,
            vMin: _minDensityThreshold,
            vMax: 300.0f,
            format: "%.3f",
            flags: ImGuiSliderFlags.AlwaysClamp) || thChanged;
        if (thChanged)
        {
            _presenter.ChangeDensityThresholds(_minDensityThreshold, _maxDensityThreshold);
        }
    }

    protected override void GetCurrentStates()
    {
        base.GetCurrentStates();

        _minDensityThreshold = _presenter.MinDensityThreshold;
        _maxDensityThreshold = _presenter.MaxDensityThreshold;
    }
}
