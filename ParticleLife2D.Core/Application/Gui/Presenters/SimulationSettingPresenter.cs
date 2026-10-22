using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Simulation;
using System;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class SimulationSettingPresenter
{
    private readonly ISpaceState _space;
    private readonly ICommandSender _spaceCommandSender;

    public bool SimulationPlaying => _space.SimulationPlaying;
    public bool SpaceWrappedBoundary => _space.WrappedBoundary;
    public float TimeStepFactor => _space.TimeStepFactor;
    public float RepulsionFactor => _space.RepulsionFactor;
    public float VelocityDecayRatio => _space.VelocityDecayRatio;

    public SimulationSettingPresenter(
        ISpaceState space,
        [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender)
    {
        _space = space;
        _spaceCommandSender = spaceCommandSender;
    }

    public void ChangeSimulationSettings(bool simulationPlaying,
                                         bool wrappedBoundary,
                                         float timeStepFactor,
                                         float repulsionFactor,
                                         float velocityDecayRatio)
    {
        _spaceCommandSender.Send(new ChangeSimulationControlCommand(
            SimulationPlaying: simulationPlaying,
            WrappedBoundary: wrappedBoundary,
            TimeStepFactor: timeStepFactor));

        _spaceCommandSender.Send(new ChangePhysicsParameterCommand(
            RepulsionFactor: repulsionFactor,
            VelocityDecayRatio: velocityDecayRatio));
    }

    public void RequestManualSimulationSteps(int steps)
    {
        _spaceCommandSender.Send(new ManualSimulationStepCommand(Math.Max(steps, 1)));
    }
}
