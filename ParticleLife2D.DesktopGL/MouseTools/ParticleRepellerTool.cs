using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.MonoGameCore;
using ParticleLife2D.DesktopGL.Simulation;
using System;

namespace ParticleLife2D.DesktopGL.MouseTools;

public class ParticleRepellerTool : IMouseTool
{
    private readonly ICommandSender _spaceCommandSender;
    private readonly WorldCursor _cursor;

    private float _repellingForce;

    public float RepellingForce
    {
        get => _repellingForce;
        set => _repellingForce = Math.Max(value, 0.0f);
    }

    public ParticleRepellerTool(ICommandSender spaceCommandSender, WorldCursor cursor, float repellingForce)
    {
        _spaceCommandSender = spaceCommandSender;
        _cursor = cursor;

        RepellingForce = repellingForce;
    }

    public void Apply(float effectRadius, int targetParticleType)
    {
        _spaceCommandSender.Send(new ApplyParticleAttractorCommand(
            Position: _cursor.Position,
            EffectRadius: effectRadius,
            AttractionFactor: -1 * _repellingForce,
            TargetParticleType: targetParticleType));
    }
}
