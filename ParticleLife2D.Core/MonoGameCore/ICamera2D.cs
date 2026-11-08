using Microsoft.Xna.Framework;

namespace ParticleLife2D.Core.MonoGameCore;

public interface ICamera2D
{
    public float ZoomSensitivity { get; }
    public float ZoomSmoothness { get; }
    public float PanningSmoothness { get; }

    public Vector2 TargetPosition { get; }
    public Vector2 CurrentPosition { get; }
    public float TargetZoom { get; }
    public float CurrentZoom { get; }

    public float MinZoom { get; }
    public float MaxZoom { get; }
}
