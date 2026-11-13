using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Extensions;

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
        if (ImGui.Button("Reset Camera View"))
        {
            _presenter.ResetCameraViewport();
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

        // Zoom sensitivity
        bool settingChanged = ImGui.SliderFloat(
            "Zoom Sensitivity", ref _zoomSensitivity, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp);
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

        // Zoom smoothness
        settingChanged = ImGui.SliderFloat(
            "Zoom Smoothness", ref _zoomSmoothness, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

        // Panning smoothness
        settingChanged = ImGui.SliderFloat(
            "Panning Smoothness", ref _panningSmoothness, 0.0f, 1.0f, "%.3f", ImGuiSliderFlags.AlwaysClamp)
            || settingChanged;
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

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
