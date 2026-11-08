using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class ControlWindowPresenter
{
    private readonly ICommandSender _appCommandSender;
    private readonly IAppState _appState;
    private readonly ICamera2D _camera2D;

    public bool FpsOverlayVisible => _appState.FpsOverlayVisible;
    public bool SpaceBorderVisible => _appState.SpaceBorderVisible;
    public bool PartitioningGridVisible => _appState.PartitioningGridVisible;
    public float CameraZoomSensitivity => _camera2D.ZoomSensitivity;
    public float CameraZoomSmoothness => _camera2D.ZoomSmoothness;
    public float CameraPanningSmoothness => _camera2D.PanningSmoothness;

    public ControlWindowPresenter([FromKeyedServices(CommandHandlerServiceKey.App)] ICommandSender appCommandSender,
                                  IAppState appState,
                                  ICamera2D camera2D)
    {
        _appCommandSender = appCommandSender;
        _appState = appState;
        _camera2D = camera2D;
    }

    public void RequestExitingApplication()
    {
        _appCommandSender.Send(new ExitApplicationCommand());
    }

    public void ResetCameraViewport()
    {
        _appCommandSender.Send(new ResetCameraViewportCommand());
    }

    public void ChangeFpsOverlayVisible(bool visible)
    {
        _appCommandSender.Send(new ChangeFpsOverlayVisibleCommand(visible));
    }

    public void ChangeSpaceBorderVisible(bool visible)
    {
        _appCommandSender.Send(new ChangeSpaceBorderVisibleCommand(visible));
    }

    public void ChangePartitioningGridVisible(bool visible)
    {
        _appCommandSender.Send(new ChangePartitioningGridVisibleCommand(visible));
    }

    public void ChangeCameraSettings(float zoomSensitivity, float zoomSmoothness, float panningSmoothness)
    {
        _appCommandSender.Send(new ChangeCameraSettingsCommand(
            ZoomSensitivity: zoomSensitivity,
            ZoomSmoothness: zoomSmoothness,
            PanningSmoothness: panningSmoothness));
    }
}
