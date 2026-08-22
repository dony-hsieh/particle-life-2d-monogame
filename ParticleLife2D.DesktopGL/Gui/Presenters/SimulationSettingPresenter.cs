using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Command.Simulation;
using ParticleLife2D.DesktopGL.Simulation;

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
    private readonly ICommandDispatcher _spaceCommand;

    public bool SimulationPlaying => _space.SimulationPlaying;
    public bool SpaceWrappedBoundary => _space.WrappedBoundary;
    public float TimeStepFactor => _space.TimeStepFactor;
    public float RepulsionFactor => _space.RepulsionFactor;
    public float VelocityDecayRatio => _space.VelocityDecayRatio;

    public SimulationSettingPresenter(ISpaceState space)
    {
        _space = space;
        _spaceCommand = _space.CommandDispatcher;
    }

    public void ChangeSimulationSettings(SimulationSettingChange change)
    {
        _spaceCommand.Dispatch(new ChangeSimulationControlCommand(
            SimulationPlaying: change.SimulationPlaying,
            WrappedBoundary: change.WrappedBoundary,
            TimeStepFactor: change.TimeStepFactor));

        _spaceCommand.Dispatch(new ChangePhysicsParameterCommand(
            RepulsionFactor: change.RepulsionFactor,
            VelocityDecayRatio: change.VelocityDecayRatio));
    }
}
