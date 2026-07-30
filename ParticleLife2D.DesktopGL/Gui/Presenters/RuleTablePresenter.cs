using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class RuleTablePresenter
{
    private readonly Space _spaceRef;

    public ParticleTypeCollection ParticleTypeCollection => _spaceRef.ParticleTypeCollection;
    public RuleTable<float> AttractionFactors => _spaceRef.AttractionFactors;

    public RuleTablePresenter(Space space)
    {
        _spaceRef = space;
    }
}
