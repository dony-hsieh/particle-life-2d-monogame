using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Simulation;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class MaxRadiusTablePresenter : RuleTablePresenterBase
{
    public MaxRadiusTablePresenter(
        ISpaceState space,
        [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender,
        ColorScaleMappingFactory colorScaleMappingFactory)
    : base(
        space.MaxInteractionRadii,
        space.ParticleTypes,
        spaceCommandSender,
        colorScaleMappingFactory.Create([new Color(255, 165, 0), new Color(0, 90, 255)], 31))
    {
        CanValueBoundsBeModified = true;
        MinLowerBound = 1.0f;
        MaxUpperBound = 300.0f;
    }
}
