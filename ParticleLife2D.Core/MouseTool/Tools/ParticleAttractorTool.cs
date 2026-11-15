using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.Simulation;
using System;

namespace ParticleLife2D.Core.MouseTool.Tools;

public class ParticleAttractorTool : IMouseTool, IParticleAttractorTool
{
    private readonly ICommandSender _spaceCommandSender;
    private readonly IWorldCursor _worldCursor;

    private float _attractionForce;

    public float AttractionForce
    {
        get => _attractionForce;
        set => _attractionForce = Math.Max(value, 0.0f);
    }

    public ParticleAttractorTool(ICommandSender spaceCommandSender, IWorldCursor worldCursor, float attractionForce)
    {
        _spaceCommandSender = spaceCommandSender;
        _worldCursor = worldCursor;

        AttractionForce = attractionForce;
    }

    public void Apply(float effectRadius, int targetParticleType)
    {
        _spaceCommandSender.Send(new ApplyParticleAttractorCommand(
            Position: _worldCursor.Position,
            EffectRadius: effectRadius,
            AttractionFactor: _attractionForce,
            TargetParticleType: targetParticleType));
    }
}
