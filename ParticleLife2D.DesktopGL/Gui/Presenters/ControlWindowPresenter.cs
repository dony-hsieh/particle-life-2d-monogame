using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Command.MainGame;
using ParticleLife2D.DesktopGL.MonoGameCore;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class ControlWindowPresenter
{
    private readonly ICommandSender _mainGameCommandSender;
    private readonly FpsOverlay _fpsOverlay;

    public bool FpsVisible => _fpsOverlay.Visible;

    public ControlWindowPresenter([FromKeyedServices(CommandHandlerInstanceKey.MainGame)] ICommandSender commandSender,
                                  FpsOverlay fpsOverlay)
    {
        _mainGameCommandSender = commandSender;
        _fpsOverlay = fpsOverlay;
    }

    public void SetFpsVisible(bool visible)
    {
        _mainGameCommandSender.Send(new ChangeFpsVisibleCommand(visible));
    }

    public void ResetCameraViewport()
    {
        _mainGameCommandSender.Send(new ResetCameraViewportCommand());
    }

    public void RequestExitingApplication()
    {
        _mainGameCommandSender.Send(new ExitApplicationCommand());
    }
}
