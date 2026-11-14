using Microsoft.Xna.Framework;
using ParticleLife2D.Core.MonoGameCore;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class InfoOverlayPresenter
{
    private readonly IFpsCounter _fpsCounter;
    private readonly IWorldCursor _worldCursor;

    public double Fps => _fpsCounter.Fps;
    public double LastElapsedTime => _fpsCounter.LastElapsedTime;
    public int LastFrameCount => _fpsCounter.LastFrameCount;

    public Vector2 MouseWorldPosition => _worldCursor.Position;

    public InfoOverlayPresenter(IFpsCounter fpsCounter, IWorldCursor worldCursor)
    {
        _fpsCounter = fpsCounter;
        _worldCursor = worldCursor;
    }
}
