namespace ParticleLife2D.Core.Command;

public interface ICommandSender
{
    public void Send(ICommand command);
}
