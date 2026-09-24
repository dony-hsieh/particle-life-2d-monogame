using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.Simulation;
using System;

namespace ParticleLife2D.Core.MouseTools;

public class ParticleAttractorTool : IMouseTool
{
    private readonly ICommandSender _spaceCommandSender;
    private readonly WorldCursor _cursor;

    private float _attractionForce;

    public float AttractionForce
    {
        get => _attractionForce;
        set => _attractionForce = Math.Max(value, 0.0f);
    }

    public ParticleAttractorTool(ICommandSender spaceCommandSender, WorldCursor cursor, float attractionForce)
    {
        _spaceCommandSender = spaceCommandSender;
        _cursor = cursor;

        AttractionForce = attractionForce;
    }

    public void Apply(float effectRadius, int targetParticleType)
    {
        _spaceCommandSender.Send(new ApplyParticleAttractorCommand(
            Position: _cursor.Position,
            EffectRadius: effectRadius,
            AttractionFactor: _attractionForce,
            TargetParticleType: targetParticleType));
    }
}
