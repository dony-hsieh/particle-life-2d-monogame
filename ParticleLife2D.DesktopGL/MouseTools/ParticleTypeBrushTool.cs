using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.MonoGameCore;
using ParticleLife2D.DesktopGL.Simulation;
using System;

namespace ParticleLife2D.DesktopGL.MouseTools;

/// <summary>
/// ## 當設置 UseFilter 為 true : <br/>
/// - Filter type 不能是隨機 (-1)。 <br/>
/// - 設置 Target type : <br/>
///     -- Target type is -1 : 將範圍內原本屬於 Filter type 的粒子變成不包含 Filter type 的隨機種類。 <br/>
///     -- Target type is not -1 : 將範圍內原本屬於 Filter type 的粒子變成 Target type。 <br/>
/// 
/// ## 當設置 UseFilter 為 false : <br/>
/// - Filter type 無效。 <br/>
/// - 設置 Target type : 將範圍內所有粒子變成 Target type (-1 時隨機)。 <br/>
/// </summary>
public class ParticleTypeBrushTool : IMouseTool
{
    private readonly ICommandSender _spaceCommandSender;
    private readonly WorldCursor _cursor;

    private int _filterParticleType;

    public bool UseFilter { get; set; }
    public int FilterParticleType
    {
        get => _filterParticleType;
        set => _filterParticleType = Math.Max(value, 0);
    }

    public ParticleTypeBrushTool(ICommandSender spaceCommandSender, WorldCursor cursor)
    {
        _spaceCommandSender = spaceCommandSender;
        _cursor = cursor;

        UseFilter = false;
        FilterParticleType = 0;
    }

    public void Apply(float effectRadius, int targetParticleType)
    {
        if (UseFilter && _filterParticleType == targetParticleType) { return; }

        _spaceCommandSender.Send(new ApplyParticleTypeBrushCommand(
            Position: _cursor.Position,
            EffectRadius: effectRadius,
            UseFilter: UseFilter,
            TargetParticleType: targetParticleType,
            FilterParticleType: _filterParticleType));
    }
}
