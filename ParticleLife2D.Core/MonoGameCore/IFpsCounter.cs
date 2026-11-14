namespace ParticleLife2D.Core.MonoGameCore;

public interface IFpsCounter
{
    public double Fps { get; }
    public double LastElapsedTime { get; }
    public int LastFrameCount { get; }
}
