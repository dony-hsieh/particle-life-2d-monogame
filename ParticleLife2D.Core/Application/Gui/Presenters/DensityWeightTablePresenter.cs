using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Simulation;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class DensityWeightTablePresenter : RuleTablePresenterBase
{
    private readonly ISpaceState _space;

    public float MinDensityThreshold => _space.MinDensityThreshold;
    public float MaxDensityThreshold => _space.MaxDensityThreshold;

    public DensityWeightTablePresenter(
        ISpaceState space,
        [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender,
        ColorScaleMappingFactory colorScaleMappingFactory)
    : base(
        space,
        spaceCommandSender,
        colorScaleMappingFactory.Create([new Color(0, 200, 200), new Color(200 ,0, 200)], 31),
        space => space.DensityWeights)
    {
        _space = space;
    }

    public void ResetDensityWeights()
    {
        SpaceCommandSender.Send(new ResetDensityWeightsCommand());
    }

    public void ChangeDensityThresholds(float minDensityThreshold, float maxDensityThreshold)
    {
        SpaceCommandSender.Send(new ChangeDensityThresholdsCommand(
            MinDensityThreshold: minDensityThreshold,
            MaxDensityThreshold: maxDensityThreshold));
    }
}
