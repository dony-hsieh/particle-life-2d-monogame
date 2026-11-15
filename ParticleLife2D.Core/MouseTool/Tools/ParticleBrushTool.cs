using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.Simulation;
using System;

namespace ParticleLife2D.Core.MouseTool.Tools;

public class ParticleBrushTool : IMouseTool, IParticleBrushTool
{
    private readonly ICommandSender _spaceCommandSender;
    private readonly IWorldCursor _worldCursor;

    private int _particleNumber;

    public int ParticleNumber
    {
        get => _particleNumber;
        set => _particleNumber = Math.Max(value, 1);
    }

    public ParticleBrushTool(ICommandSender spaceCommandSender, IWorldCursor worldCursor, int particleNumber)
    {
        _spaceCommandSender = spaceCommandSender;
        _worldCursor = worldCursor;

        ParticleNumber = particleNumber;
    }

    public void Apply(float effectRadius, int targetParticleType)
    {
        _spaceCommandSender.Send(new ApplyParticleBrushCommand(
            Position: _worldCursor.Position,
            EffectRadius: effectRadius,
            ParticleNumber: _particleNumber,
            TargetParticleType: targetParticleType));
    }
}
