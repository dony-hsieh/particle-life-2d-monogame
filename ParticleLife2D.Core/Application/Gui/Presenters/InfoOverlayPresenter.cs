using Microsoft.Xna.Framework;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.Simulation;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class InfoOverlayPresenter
{
    private readonly IFpsCounter _fpsCounter;
    private readonly IWorldCursor _worldCursor;
    private readonly ISpaceState _space;

    public double Fps => _fpsCounter.Fps;
    public double LastElapsedTime => _fpsCounter.LastElapsedTime;
    public int LastFrameCount => _fpsCounter.LastFrameCount;

    public Vector2 MouseWorldPosition => _worldCursor.Position;

    public int MaxCellParticleCount => _space.UniformGrid.MaxCellParticleCount;
    public int UGParallelBatchCount => _space.UniformGridBatching.BatchCount;

    public InfoOverlayPresenter(IFpsCounter fpsCounter, IWorldCursor worldCursor, ISpaceState space)
    {
        _fpsCounter = fpsCounter;
        _worldCursor = worldCursor;
        _space = space;
    }
}
