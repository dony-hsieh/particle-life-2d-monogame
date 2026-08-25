using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class MaxRadiusTablePresenter : RuleTablePresenterBase
{
    public MaxRadiusTablePresenter(ISpaceState space,
                                   [FromKeyedServices(CommandHandlerInstanceKey.Space)] ICommandSender commandSender,
                                   ColorScaleMappingFactory colorScaleMappingFactory)
        : base(
            space.MaxInteractionRadii,
            space.ParticleTypes,
            commandSender,
            colorScaleMappingFactory.Create([new Color(255, 165, 0), new Color(0, 90, 255)], 31))
    {
        CanValueBoundsBeModified = true;
        MinLowerBound = 1.0f;
        MaxUpperBound = 300.0f;
    }
}
