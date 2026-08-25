using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Command.MainGame;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class ControlWindowPresenter
{
    private readonly ICommandSender _mainGameCommandSender;
    private readonly IMainGameState _mainGameState;

    public bool FpsOverlayVisible => _mainGameState.FpsOverlayVisible;
    public bool SpaceBorderVisible => _mainGameState.SpaceBorderVisible;
    public bool PartitioningGridVisible => _mainGameState.PartitioningGridVisible;
    public float CameraZoomSensitivity => _mainGameState.CameraZoomSensitivity;
    public float CameraZoomSmoothness => _mainGameState.CameraZoomSmoothness;
    public float CameraPanningSmoothness => _mainGameState.CameraPanningSmoothness;

    public ControlWindowPresenter([FromKeyedServices(CommandHandlerInstanceKey.MainGame)] ICommandSender commandSender,
                                  IMainGameState mainGameState)
    {
        _mainGameCommandSender = commandSender;
        _mainGameState = mainGameState;
    }

    public void RequestExitingApplication()
    {
        _mainGameCommandSender.Send(new ExitApplicationCommand());
    }

    public void ResetCameraViewport()
    {
        _mainGameCommandSender.Send(new ResetCameraViewportCommand());
    }

    public void ChangeFpsOverlayVisible(bool visible)
    {
        _mainGameCommandSender.Send(new ChangeFpsOverlayVisibleCommand(visible));
    }

    public void ChangeSpaceBorderVisible(bool visible)
    {
        _mainGameCommandSender.Send(new ChangeSpaceBorderVisibleCommand(visible));
    }

    public void ChangePartitioningGridVisible(bool visible)
    {
        _mainGameCommandSender.Send(new ChangePartitioningGridVisibleCommand(visible));
    }

    public void ChangeCameraSettings(float zoomSensitivity, float zoomSmoothness, float panningSmoothness)
    {
        _mainGameCommandSender.Send(new ChangeCameraSettingsCommand(
            ZoomSensitivity: zoomSensitivity,
            ZoomSmoothness: zoomSmoothness,
            PanningSmoothness: panningSmoothness));
    }
}
