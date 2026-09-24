using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.Simulation;
using System;

namespace ParticleLife2D.Core.MouseTools;

public class ParticleBrushTool : IMouseTool
{
    private readonly ICommandSender _spaceCommandSender;
    private readonly WorldCursor _cursor;

    private int _particleNumber;

    public int ParticleNumber
    {
        get => _particleNumber;
        set => _particleNumber = Math.Max(value, 1);
    }

    public ParticleBrushTool(ICommandSender spaceCommandSender, WorldCursor cursor, int particleNumber)
    {
        _spaceCommandSender = spaceCommandSender;
        _cursor = cursor;

        ParticleNumber = particleNumber;
    }

    public void Apply(float effectRadius, int targetParticleType)
    {
        _spaceCommandSender.Send(new ApplyParticleBrushCommand(
            Position: _cursor.Position,
            EffectRadius: effectRadius,
            ParticleNumber: _particleNumber,
            TargetParticleType: targetParticleType));
    }
}
