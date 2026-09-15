using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.MonoGameCore;
using ParticleLife2D.DesktopGL.Simulation;

namespace ParticleLife2D.DesktopGL.MouseTools;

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
