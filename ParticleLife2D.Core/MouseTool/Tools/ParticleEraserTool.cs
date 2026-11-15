using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.Simulation;

namespace ParticleLife2D.Core.MouseTool.Tools;

public class ParticleEraserTool : IMouseTool
{
    private readonly ICommandSender _spaceCommandSender;
    private readonly IWorldCursor _worldCursor;

    public ParticleEraserTool(ICommandSender spaceCommandSender, IWorldCursor worldCursor)
    {
        _spaceCommandSender = spaceCommandSender;
        _worldCursor = worldCursor;
    }

    public void Apply(float effectRadius, int targetParticleType)
    {
        _spaceCommandSender.Send(new ApplyParticleEraserCommand(
            Position: _worldCursor.Position,
            EffectRadius: effectRadius,
            TargetParticleType: targetParticleType));
    }
}
