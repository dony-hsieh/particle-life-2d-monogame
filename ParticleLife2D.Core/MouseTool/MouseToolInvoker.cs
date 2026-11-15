using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MonoGameCore;
using ParticleLife2D.Core.MonoGameCore.Input;
using ParticleLife2D.Core.MouseTool.Tools;
using ParticleLife2D.Core.Simulation;
using System;

namespace ParticleLife2D.Core.MouseTool;

public class MouseToolInvoker : IMouseToolInvoker
{
    private readonly ISpaceState _space;
    private readonly IWorldCursor _worldCursor;

    private readonly ParticleAttractorTool _particleAttractorTool;
    private readonly ParticleRepellerTool _particleRepellerTool;
    private readonly ParticleTypeBrushTool _particleTypeBrushTool;
    private readonly ParticleBrushTool _particleBrushTool;
    private readonly ParticleEraserTool _particleEraserTool;

    private bool _isToolApplicable;
    private float _effectRadius;
    private int _targetParticleType;
    private MouseToolType _activeToolType;
    private IMouseTool? _activeTool;

    public MouseToolType ActiveToolType => _activeToolType;
    public bool IsToolApplicable => _isToolApplicable;
    public bool IsToolActive => _activeToolType != MouseToolType.None;

    public IParticleAttractorTool ParticleAttractorTool => _particleAttractorTool;
    public IParticleRepellerTool ParticleRepellerTool => _particleRepellerTool;
    public IParticleTypeBrushTool ParticleTypeBrushTool => _particleTypeBrushTool;
    public IParticleBrushTool ParticleBrushTool => _particleBrushTool;

    public float EffectRadius
    {
        get => _effectRadius;
        set => _effectRadius = Math.Max(value, 1.0f);
    }
    public int TargetParticleType
    {
        get => _targetParticleType;
        set => _targetParticleType = Math.Clamp(value, -1, _space.ParticleTypes.Count - 1);
    }

    public MouseToolInvoker([FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender,
                            IWorldCursor worldCursor,
                            ISpaceState space)
    {
        _space = space;
        _worldCursor = worldCursor;

        _particleAttractorTool = new ParticleAttractorTool(spaceCommandSender, worldCursor, 8.0f);
        _particleRepellerTool = new ParticleRepellerTool(spaceCommandSender, worldCursor, 8.0f);
        _particleTypeBrushTool = new ParticleTypeBrushTool(spaceCommandSender, worldCursor);
        _particleBrushTool = new ParticleBrushTool(spaceCommandSender, worldCursor, 8);
        _particleEraserTool = new ParticleEraserTool(spaceCommandSender, worldCursor);

        EffectRadius = 120.0f;
        TargetParticleType = -1;
        _activeToolType = MouseToolType.None;
        _activeTool = null;
    }

    public void SetActiveTool(MouseToolType mouseToolType)
    {
        if (_activeToolType != mouseToolType)
        {
            _activeToolType = mouseToolType;
            _activeTool = _activeToolType switch
            {
                MouseToolType.ParticleAttractor => _particleAttractorTool,
                MouseToolType.ParticleRepeller => _particleRepellerTool,
                MouseToolType.ParticleTypeBrush => _particleTypeBrushTool,
                MouseToolType.ParticleBrush => _particleBrushTool,
                MouseToolType.ParticleEraser => _particleEraserTool,
                _ => null
            };
        }
    }

    public void Update(MouseInfo mouse)
    {
        _isToolApplicable = IsToolActive && !IsCursorOutOfSpace();

        if (_isToolApplicable && mouse.IsButtonPressing(MouseButton.Right))
        {
            // Check if target particle type property is valid or out of range
            int maxParticleTypeId = _space.ParticleTypes.Count - 1;
            if (_targetParticleType > maxParticleTypeId)
            {
                _targetParticleType = maxParticleTypeId;
            }
            if (ParticleTypeBrushTool.FilterParticleType > maxParticleTypeId)
            {
                ParticleTypeBrushTool.FilterParticleType = maxParticleTypeId;
            }

            _activeTool?.Apply(_effectRadius, _targetParticleType);
        }
    }

    private bool IsCursorOutOfSpace()
    {
        return _worldCursor.Position.X < 0
            || _worldCursor.Position.X > _space.Width
            || _worldCursor.Position.Y < 0
            || _worldCursor.Position.Y > _space.Height;
    }
}
