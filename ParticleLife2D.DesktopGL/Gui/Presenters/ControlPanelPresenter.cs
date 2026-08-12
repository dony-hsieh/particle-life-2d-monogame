using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Command;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public struct SimulationSettingChange
{
    public bool SimulationPlaying;
    public bool WrappedBoundary;
    public float TimeStepFactor;
    public float RepulsionFactor;
    public float VelocityDecayRatio;
}

public class ControlPanelPresenter
{
    private readonly ISpaceState _space;
    private readonly IReadOnlyParticleTypeCollection _particleTypes;
    private readonly ICommandDispatcher _commandDispatcher;

    public ISpaceState Space => _space;

    public int MaxParticleTypeNumber => 16;
    public int ParticleNumberChangeStep => 250;

    public bool SimulationPlaying => _space.SimulationPlaying;
    public bool SpaceWrappedBoundary => _space.WrappedBoundary;
    public float TimeStepFactor => _space.TimeStepFactor;
    public float RepulsionFactor => _space.RepulsionFactor;
    public float VelocityDecayRatio => _space.VelocityDecayRatio;
    public int ParticleTypeNumber => _particleTypes.Count;
    public int ParticleNumber => _space.Particles.Count;

    public ControlPanelPresenter(ISpaceState space)
    {
        _space = space;
        _particleTypes = space.ParticleTypes;
        _commandDispatcher = space.CommandDispatcher;
    }

    public void ChangeSimulationSettings(in SimulationSettingChange change)
    {
        _commandDispatcher.Dispatch(new ChangeSimulationControlCommand(
            SimulationPlaying: change.SimulationPlaying,
            WrappedBoundary: change.WrappedBoundary,
            TimeStepFactor: change.TimeStepFactor));

        _commandDispatcher.Dispatch(new ChangePhysicsParameterCommand(
            RepulsionFactor: change.RepulsionFactor,
            VelocityDecayRatio: change.VelocityDecayRatio));
    }

    public void ChangeParticleNumber(int number)
    {
        int diff = number - _space.Particles.Count;

        if (diff > 0)
        {
            _commandDispatcher.Dispatch(new AddParticlesCommand(diff));
        }
        else if (diff < 0)
        {
            _commandDispatcher.Dispatch(new RemoveParticlesCommand(-1 * diff));
        }
    }

    public void IncreaseParticleNumberByStep()
    {
        _commandDispatcher.Dispatch(new AddParticlesCommand(ParticleNumberChangeStep));
    }

    public void DecreaseParticleNumberByStep()
    {
        _commandDispatcher.Dispatch(new RemoveParticlesCommand(ParticleNumberChangeStep));
    }

    public void AddParticleType()
    {
        _commandDispatcher.Dispatch(new AddParticleTypeCommand());
    }

    public void RemoveParticleType()
    {
        _commandDispatcher.Dispatch(new RemoveParticleTypeCommand());
    }

    public void GetParticleTypeColors(ref NumVector4[] container)
    {
        if (container.Length != _particleTypes.Count)
        {
            container = new NumVector4[_particleTypes.Count];
        }

        for (int i = 0; i < container.Length; i++)
        {
            container[i] = _particleTypes[i].ToNormalizedRgbaVector();
        }
    }

    public void ChangeParticleTypeColor(int particleTypeId, in NumVector4 color)
    {
        _commandDispatcher.Dispatch(new ChangeParticleTypeColorCommand(
            particleTypeId,
            Color.FromRgbaVector(in color)));
    }
}
