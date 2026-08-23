using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Command.Space;
using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class DensityWeightTablePresenter : RuleTablePresenterBase
{
    private readonly ISpaceState _space;

    public float MinDensityThreshold => _space.MinDensityThreshold;
    public float MaxDensityThreshold => _space.MaxDensityThreshold;

    public DensityWeightTablePresenter(ISpaceState space,
                                       [FromKeyedServices(CommandHandlerInstanceKey.Space)] ICommandSender commandSender,
                                       ColorScaleMappingFactory colorScaleMappingFactory)
        : base(
            space.DensityWeights,
            space.ParticleTypes,
            commandSender,
            colorScaleMappingFactory.Create([new Color(0, 200, 200), new Color(200 ,0, 200)], 31))
    {
        _space = space;
    }

    public void ResetDensityWeights()
    {
        _spaceCommandSender.Send(new ResetDensityWeightsCommand());
    }

    public void ChangeDensityThresholds(float minDensityThreshold, float maxDensityThreshold)
    {
        _spaceCommandSender.Send(new ChangeDensityThresholdsCommand(
            MinDensityThreshold: minDensityThreshold,
            MaxDensityThreshold: maxDensityThreshold));
    }
}
