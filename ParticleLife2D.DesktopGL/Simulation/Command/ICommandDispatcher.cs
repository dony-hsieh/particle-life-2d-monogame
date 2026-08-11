namespace ParticleLife2D.DesktopGL.Simulation.Command;

public interface ICommandDispatcher
{
    public void Dispatch(ICommand command);
}
