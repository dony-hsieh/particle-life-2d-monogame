using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class ControlPanelPresenter
{
    private readonly ISpaceState _space;

    public ISpaceState Space => _space;

    public int MaxParticleTypeNumber => 16;

    public bool IsSimulationPlaying => _space.SimulationPlaying;
    public bool IsSpaceBoundaryWrapped => _space.WrappedBoundary;
    public float TimeStepFactor => _space.TimeStepFactor;
    public float RepulsionFactor => _space.RepulsionFactor;
    public float VelocityDecayRatio => _space.VelocityDecayRatio;
    public int ParticleTypeNumber => _space.ParticleTypes.Count;
    public int ParticleNumber => _space.Particles.Count;

    public ControlPanelPresenter(ISpaceState space)
    {
        _space = space;
    }

    public void SetSimulationPlaying(bool play)
    {
        _space.SimulationPlaying = play;
    }

    public void SetSpaceBoundaryWrapped(bool wrappedBoundary)
    {
        _space.WrappedBoundary = wrappedBoundary;
    }

    public void ChangeTimeStepFactor(float timeStepFactor)
    {
        _space.TimeStepFactor = timeStepFactor;
    }

    public void ChangeRepulsionFactor(float repulsionFactor)
    {
        _space.RepulsionFactor = repulsionFactor;
    }

    public void ChangeVelocityDecayRatio(float velocityDecayFactor)
    {
        _space.VelocityDecayRatio = velocityDecayFactor;
    }

    public void AddParticleType()
    {
        // TODO
    }

    public void RemoveParticleType()
    {
        // TODO
    }

    public void AddParticles(int number)
    {
        // TODO
    }

    public void RemoveParticles(int number)
    {
        // TODO
    }

    public void SetParticleNumber(int number)
    {
        // TODO
    }
}
