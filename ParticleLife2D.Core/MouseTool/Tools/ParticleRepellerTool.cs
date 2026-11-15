using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.Simulation;
using System;

namespace ParticleLife2D.Core.MouseTool.Tools;

public class ParticleRepellerTool : IMouseTool, IParticleRepellerTool
{
    private readonly ICommandSender _spaceCommandSender;
    private readonly IWorldCursor _worldCursor;

    private float _repellingForce;

    public float RepellingForce
    {
        get => _repellingForce;
        set => _repellingForce = Math.Max(value, 0.0f);
    }

    public ParticleRepellerTool(ICommandSender spaceCommandSender, IWorldCursor worldCursor, float repellingForce)
    {
        _spaceCommandSender = spaceCommandSender;
        _worldCursor = worldCursor;

        RepellingForce = repellingForce;
    }

    public void Apply(float effectRadius, int targetParticleType)
    {
        _spaceCommandSender.Send(new ApplyParticleAttractorCommand(
            Position: _worldCursor.Position,
            EffectRadius: effectRadius,
            AttractionFactor: -1 * _repellingForce,
            TargetParticleType: targetParticleType));
    }
}
