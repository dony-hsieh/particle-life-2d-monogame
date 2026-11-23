using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class CameraSettingPresenter
{
    private readonly ICommandSender _appCommandSender;
    private readonly ICamera2D _camera2D;

    public float ZoomSensitivity => _camera2D.ZoomSensitivity;
    public float ZoomSmoothness => _camera2D.ZoomSmoothness;
    public float PanningSmoothness => _camera2D.PanningSmoothness;
    public float MinZoom => _camera2D.MinZoom;
    public float MaxZoom => _camera2D.MaxZoom;

    public CameraSettingPresenter(
        [FromKeyedServices(CommandHandlerServiceKey.App)] ICommandSender appCommandSender,
        ICamera2D camera2D)
    {
        _appCommandSender = appCommandSender;
        _camera2D = camera2D;
    }

    public void ResetCameraViewport()
    {
        _appCommandSender.Send(new ResetCameraViewportCommand());
    }

    public void ResetCameraSettings()
    {
        _appCommandSender.Send(new ResetCameraSettingsCommand());
    }

    public void ChangeCameraSettings(float zoomSensitivity,
                                     float zoomSmoothness,
                                     float panningSmoothness)
    {
        _appCommandSender.Send(new ChangeCameraSettingsCommand(
            ZoomSensitivity: zoomSensitivity,
            ZoomSmoothness: zoomSmoothness,
            PanningSmoothness: panningSmoothness));
    }
}
