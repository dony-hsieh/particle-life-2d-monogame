namespace ParticleLife2D.DesktopGL.Command;

public interface ICommandDispatcher
{
    public void Dispatch(ICommand command);
}
