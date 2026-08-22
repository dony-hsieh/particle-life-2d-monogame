using System;

namespace ParticleLife2D.DesktopGL.Command;

public interface ICommandHandler
{
    public void AddCommandAction<TCommand>(Action<TCommand> action) where TCommand : ICommand;
    public void RemoveCommandAction(Type commandType);

    public void HandleCommands();

    public void ClearCommands();
    public void ClearActions();
}
