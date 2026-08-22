using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Command;

public class CommandHandler : ICommandHandler, ICommandSender
{
    protected readonly Queue<ICommand> _commands;
    protected readonly Dictionary<Type, Action<ICommand>> _actions;

    public CommandHandler()
    {
        _commands = new Queue<ICommand>();
        _actions = new Dictionary<Type, Action<ICommand>>();
    }

    public void AddCommandAction<TCommand>(Action<TCommand> action) where TCommand : ICommand
    {
        _actions[typeof(TCommand)] = command => action.Invoke((TCommand)command);
    }

    public void RemoveCommandAction(Type commandType)
    {
        _actions.Remove(commandType);
    }

    public void Send(ICommand command)
    {
        _commands.Enqueue(command);
    }

    public void HandleCommands()
    {
        ICommand command;
        Action<ICommand>? action;

        while (_commands.Count > 0)
        {
            command = _commands.Dequeue();
            _actions.TryGetValue(command.GetType(), out action);

            action?.Invoke(command);
        }
    }

    public void ClearCommands()
    {
        _commands.Clear();
    }

    public void ClearActions()
    {
        _actions.Clear();
    }
}
