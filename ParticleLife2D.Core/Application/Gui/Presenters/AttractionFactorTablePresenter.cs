using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Simulation;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class AttractionFactorTablePresenter : RuleTablePresenterBase
{
    public AttractionFactorTablePresenter(
        ISpaceState space,
        [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender)
    : base(
        space,
        spaceCommandSender,
        new ColorMap(31, [new Color(255, 0, 0), new Color(0, 0, 255)]),
        space => space.AttractionFactors)
    {
        
    }
}
