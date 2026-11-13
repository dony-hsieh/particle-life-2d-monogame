using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.Core.Command;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class ControlWindowPresenter
{
    private readonly ICommandSender _appCommandSender;
    private readonly IAppState _appState;

    public bool FpsOverlayVisible => _appState.FpsOverlayVisible;
    public bool SpaceBorderVisible => _appState.SpaceBorderVisible;
    public bool PartitioningGridVisible => _appState.PartitioningGridVisible;

    public ControlWindowPresenter([FromKeyedServices(CommandHandlerServiceKey.App)] ICommandSender appCommandSender,
                                  IAppState appState)
    {
        _appCommandSender = appCommandSender;
        _appState = appState;
    }

    public void RequestExitingApplication()
    {
        _appCommandSender.Send(new ExitApplicationCommand());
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
}
