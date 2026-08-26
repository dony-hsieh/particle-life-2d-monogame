using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Application.Gui.Presenters;

public class AttractionFactorTablePresenter : RuleTablePresenterBase
{
    public AttractionFactorTablePresenter(
        ISpaceState space,
        [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender,
        ColorScaleMappingFactory colorScaleMappingFactory)
    : base(
        space.AttractionFactors,
        space.ParticleTypes,
        spaceCommandSender,
        colorScaleMappingFactory.Create([new Color(255, 0, 0), new Color(0, 0, 255)], 31))
    {
        
    }
}
