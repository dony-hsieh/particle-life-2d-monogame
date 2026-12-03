using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using Icon = ParticleLife2D.Core.Application.Gui.MaterialSymbolsSharpFont;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class CameraSettingView : IGuiView
{
    private readonly CameraSettingPresenter _presenter;

    private float _zoomSensitivity;
    private float _zoomSmoothness;
    private float _panningSmoothness;

    public CameraSettingView(CameraSettingPresenter presenter)
    {
        _presenter = presenter;
    }

    public bool Render()
    {
        GetCurrentStates();

        // Reset camera viewport
        if (ImGui.Button($"{(char)Icon.Refresh} Reset View"))
        {
            _presenter.ResetCameraViewport();
        }

        // Reset camera settings
        ImGui.SameLine();
        if (ImGui.Button($"{(char)Icon.Refresh} Reset Settings"))
        {
            _presenter.ResetCameraSettings();
        }

        // Zoom sensitivity
        bool settingChanged = ImGui.SliderFloat(
            "Zoom Sensitivity", ref _zoomSensitivity, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp);

        // Zoom smoothness
        settingChanged = ImGui.SliderFloat(
            "Zoom Smoothness", ref _zoomSmoothness, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;

        // Panning smoothness
        settingChanged = ImGui.SliderFloat(
            "Panning Smoothness", ref _panningSmoothness, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;

        if (settingChanged)
        {
            _presenter.ChangeCameraSettings(
                _zoomSensitivity,
                _zoomSmoothness,
                _panningSmoothness);
        }

        return false;
    }

    private void GetCurrentStates()
    {
        _zoomSensitivity = _presenter.ZoomSensitivity;
        _zoomSmoothness = _presenter.ZoomSmoothness;
        _panningSmoothness = _presenter.PanningSmoothness;
    }
}
