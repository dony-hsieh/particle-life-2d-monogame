using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class ControlPanelPresenter
{
    private readonly Space _spaceRef;

    public Space SpaceRef => _spaceRef;

    public ControlPanelPresenter(Space space)
    {
        _spaceRef = space;
    }
}
