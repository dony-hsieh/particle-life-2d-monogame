using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Command.MainGame;
using ParticleLife2D.DesktopGL.MonoGameCore;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class ControlWindowPresenter
{
    private readonly ICommandSender _mainGameCommandSender;
    private readonly FpsOverlay _fpsOverlay;
    private readonly Camera2D _camera;

    public bool FpsVisible => _fpsOverlay.Visible;
    public float ZoomSensitivity => _camera.ZoomSensitivity;
    public float ZoomSmoothness => _camera.ZoomSmoothness;
    public float PanningSmoothness => _camera.PanningSmoothness;

    public ControlWindowPresenter([FromKeyedServices(CommandHandlerInstanceKey.MainGame)] ICommandSender commandSender,
                                  FpsOverlay fpsOverlay,
                                  Camera2D camera)
    {
        _mainGameCommandSender = commandSender;
        _fpsOverlay = fpsOverlay;
        _camera = camera;
    }

    public void RequestExitingApplication()
    {
        _mainGameCommandSender.Send(new ExitApplicationCommand());
    }

    public void ResetCameraViewport()
    {
        _mainGameCommandSender.Send(new ResetCameraViewportCommand());
    }

    public void ChangeFpsVisible(bool visible)
    {
        _mainGameCommandSender.Send(new ChangeFpsVisibleCommand(visible));
    }

    public void ChangeCameraSettings(float zoomSensitivity, float zoomSmoothness, float panningSmoothness)
    {
        _mainGameCommandSender.Send(new ChangeCameraSettingsCommand(
            ZoomSensitivity: zoomSensitivity,
            ZoomSmoothness: zoomSmoothness,
            PanningSmoothness: panningSmoothness));
    }
}
