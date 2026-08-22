namespace ParticleLife2D.DesktopGL.Command;

public interface ICommandSender
{
    public void Send(ICommand command);
}
