using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class AttractionFactorTablePresenter : RuleTablePresenterBase
{
    public AttractionFactorTablePresenter(ISpaceState space,
                                          [FromKeyedServices(CommandHandlerInstanceKey.Space)] ICommandSender commandSender,
                                          ColorScaleMappingFactory colorScaleMappingFactory)
        : base(
            space.AttractionFactors,
            space.ParticleTypes,
            commandSender,
            colorScaleMappingFactory.Create([new Color(255, 0, 0), new Color(0, 0, 255)], 31))
    {
        
    }
}
