using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Simulation;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class MinRadiusTablePresenter : RuleTablePresenterBase
{
    public MinRadiusTablePresenter(
        ISpaceState space,
        [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender)
    : base(
        space,
        spaceCommandSender,
        new ColorMap(31, [new Color(255, 165, 0), new Color(0, 90, 255)]),
        space => space.MinInteractionRadii)
    {
        CanValueBoundsBeModified = true;
        MinLowerBound = 1.0f;
        MaxUpperBound = 300.0f;
    }
}
