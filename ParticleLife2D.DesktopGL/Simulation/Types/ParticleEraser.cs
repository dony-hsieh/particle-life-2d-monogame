using Microsoft.Xna.Framework;

namespace ParticleLife2D.DesktopGL.Simulation.Types;

public class ParticleEraser
{
    public Vector2 Position { get; set; }
    public float EraserRadius { get; set; }
    public int TargetParticleType { get; set; }

    public ParticleEraser(Vector2 position, float eraserRadius)
    {
        Position = position;
        EraserRadius = eraserRadius;
        TargetParticleType = -1;
    }
}
