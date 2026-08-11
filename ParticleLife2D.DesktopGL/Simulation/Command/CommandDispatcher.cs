using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation.Command;

public class CommandDispatcher : ICommandDispatcher
{
    private readonly Queue<ICommand> _commands;
    private readonly Dictionary<Type, Action<ICommand>> _actions;

    public CommandDispatcher()
    {
        _commands = new Queue<ICommand>();
        _actions = new Dictionary<Type, Action<ICommand>>();
    }

    public void AddCommandAction(Type commandType, Action<ICommand> action)
    {
        if (!commandType.IsAssignableTo(typeof(ICommand)))
        {
            throw new ArgumentException("The command type is invalid.", nameof(commandType));
        }

        _actions[commandType] = action;
    }

    public void RemoveCommandAction(Type commandType)
    {
        _actions.Remove(commandType);
    }

    public void Dispatch(ICommand command)
    {
        _commands.Enqueue(command);
    }

    public void Consume()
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
