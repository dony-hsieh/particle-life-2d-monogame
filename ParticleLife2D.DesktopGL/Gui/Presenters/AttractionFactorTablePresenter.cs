using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class AttractionFactorTablePresenter : RuleTablePresenterBase
{
    public AttractionFactorTablePresenter(ISpaceState space, ColorScaleMappingFactory colorScaleMappingFactory)
        : base(
            space.ParticleTypes,
            space.AttractionFactors,
            space.CommandDispatcher,
            colorScaleMappingFactory.Create([new Color(255, 0, 0), new Color(0, 0, 255)], 31))
    {
        
    }
}
