using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class ControlPanelPresenter
{
    private readonly Space _spaceRef;

    public Space SpaceRef => _spaceRef;

    public int MaxParticleTypeNumber => 16;

    public bool IsSimulationPlaying => _spaceRef.SimulationPlayState;
    public bool IsSpaceBoundaryWrapped => _spaceRef.WrappedBoundary;
    public float TimeStepFactor => _spaceRef.TimeStepFactor;
    public float RepulsionFactor => _spaceRef.RepulsionFactor;
    public float VelocityDecayRatio => _spaceRef.VelocityDecayRatio;
    public int ParticleTypeNumber => _spaceRef.ParticleTypeCollection.Count;
    public int ParticleNumber => _spaceRef.Particles.Count;

    public ControlPanelPresenter(Space space)
    {
        _spaceRef = space;
    }

    public void SetSimulationPlayState(bool play)
    {
        _spaceRef.SimulationPlayState = play;
    }

    public void SetSpaceBoundaryWrapped(bool wrappedBoundary)
    {
        _spaceRef.WrappedBoundary = wrappedBoundary;
    }

    public void ChangeTimeStepFactor(float timeStepFactor)
    {
        _spaceRef.TimeStepFactor = timeStepFactor;
    }

    public void ChangeRepulsionFactor(float repulsionFactor)
    {
        _spaceRef.RepulsionFactor = repulsionFactor;
    }

    public void ChangeVelocityDecayRatio(float velocityDecayFactor)
    {
        _spaceRef.VelocityDecayRatio = velocityDecayFactor;
    }

    public void AddParticleType()
    {
        _spaceRef.AddParticleType();
    }

    public void RemoveParticleType()
    {
        _spaceRef.RemoveParticleType();
    }

    public void AddParticles(int number)
    {
        _spaceRef.AddParticles(number);
    }

    public void RemoveParticles(int number)
    {
        _spaceRef.RemoveParticles(number);
    }

    public void SetParticleNumber(int number)
    {
        if (number <= 0 || number == ParticleNumber) { return; }

        if (number > ParticleNumber)
        {
            _spaceRef.AddParticles(number - ParticleNumber);
        }
        else
        {
            _spaceRef.RemoveParticles(ParticleNumber - number);
        }
    }
}
