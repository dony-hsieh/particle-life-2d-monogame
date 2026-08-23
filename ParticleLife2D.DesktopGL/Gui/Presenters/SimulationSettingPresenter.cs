using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Command.Space;
using ParticleLife2D.DesktopGL.Simulation;
using System;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public struct SimulationSettingChange
{
    public bool SimulationPlaying;
    public bool WrappedBoundary;
    public float TimeStepFactor;
    public float RepulsionFactor;
    public float VelocityDecayRatio;
}

public class SimulationSettingPresenter
{
    private readonly ISpaceState _space;
    private readonly ICommandSender _spaceCommandSender;

    public bool SimulationPlaying => _space.SimulationPlaying;
    public bool SpaceWrappedBoundary => _space.WrappedBoundary;
    public float TimeStepFactor => _space.TimeStepFactor;
    public float RepulsionFactor => _space.RepulsionFactor;
    public float VelocityDecayRatio => _space.VelocityDecayRatio;

    public SimulationSettingPresenter(ISpaceState space,
                                      [FromKeyedServices(CommandHandlerInstanceKey.Space)] ICommandSender commandSender)
    {
        _space = space;
        _spaceCommandSender = commandSender;
    }

    public void ChangeSimulationSettings(SimulationSettingChange change)
    {
        _spaceCommandSender.Send(new ChangeSimulationControlCommand(
            SimulationPlaying: change.SimulationPlaying,
            WrappedBoundary: change.WrappedBoundary,
            TimeStepFactor: change.TimeStepFactor));

        _spaceCommandSender.Send(new ChangePhysicsParameterCommand(
            RepulsionFactor: change.RepulsionFactor,
            VelocityDecayRatio: change.VelocityDecayRatio));
    }

    public void RequestManualSimulationSteps(int steps)
    {
        _spaceCommandSender.Send(new ManualSimulationStepCommand(Math.Max(steps, 1)));
    }
}
