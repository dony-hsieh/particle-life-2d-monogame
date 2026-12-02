using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Simulation;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class ControlWindowPresenter
{
    private readonly ICommandSender _appCommandSender;
    private readonly ICommandSender _spaceCommandSender;
    private readonly IAppState _appState;
    private readonly ISpaceState _space;

    public bool SpaceBorderVisible => _appState.SpaceBorderVisible;
    public bool PartitioningGridVisible => _appState.PartitioningGridVisible;
    public int UGParallelBatchSize => _space.UGParallelBatchSize;

    public ControlWindowPresenter(
        [FromKeyedServices(CommandHandlerServiceKey.App)] ICommandSender appCommandSender,
        [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender,
        IAppState appState,
        ISpaceState space)
    {
        _appCommandSender = appCommandSender;
        _spaceCommandSender = spaceCommandSender;
        _appState = appState;
        _space = space;
    }

    public void RequestExitingApplication()
    {
        _appCommandSender.Send(new ExitApplicationCommand());
    }

    public void ChangeSpaceBorderVisible(bool visible)
    {
        _appCommandSender.Send(new ChangeSpaceBorderVisibleCommand(visible));
    }

    public void ChangePartitioningGridVisible(bool visible)
    {
        _appCommandSender.Send(new ChangePartitioningGridVisibleCommand(visible));
    }

    public void ChangeUGParallelBatchSize(int ugParallelBatchSize)
    {
        _spaceCommandSender.Send(new ChangeUGParallelBatchSize(ugParallelBatchSize));
    }
}
