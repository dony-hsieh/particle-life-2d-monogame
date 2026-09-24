using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.Simulation;

namespace ParticleLife2D.Core.MouseTools;

public class ParticleEraserTool : IMouseTool
{
    private readonly ICommandSender _spaceCommandSender;
    private readonly WorldCursor _cursor;

    public ParticleEraserTool(ICommandSender spaceCommandSender, WorldCursor cursor)
    {
        _spaceCommandSender = spaceCommandSender;
        _cursor = cursor;
    }

    public void Apply(float effectRadius, int targetParticleType)
    {
        _spaceCommandSender.Send(new ApplyParticleEraserCommand(
            Position: _cursor.Position,
            EffectRadius: effectRadius,
            TargetParticleType: targetParticleType));
    }
}
