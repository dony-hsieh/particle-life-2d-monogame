using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class MinRadiusTablePresenter : RuleTablePresenterBase
{
    public MinRadiusTablePresenter(ISpaceState space, ColorScaleMappingFactory colorScaleMappingFactory)
        : base(
            space.MinInteractionRadii,
            space.ParticleTypes,
            space.CommandDispatcher,
            colorScaleMappingFactory.Create([new Color(255, 165, 0), new Color(0, 90, 255)], 31))
    {
        CanValueBoundsBeModified = true;
    }
}
