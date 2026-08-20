using ParticleLife2D.DesktopGL.MonoGameCore;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class ControlWindowPresenter
{
    private readonly FpsOverlay _fpsOverlay;

    public bool FpsVisible => _fpsOverlay.Visible;

    public ControlWindowPresenter(FpsOverlay fpsOverlay)
    {
        _fpsOverlay = fpsOverlay;
    }

    public void SetFpsVisible(bool visible)
    {
        _fpsOverlay.Visible = visible;
    }
}
