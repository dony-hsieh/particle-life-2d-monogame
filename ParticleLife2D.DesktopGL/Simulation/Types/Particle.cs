using Microsoft.Xna.Framework;

namespace ParticleLife2D.DesktopGL.Simulation.Types;

public class Particle
{
    public int ParticleType { get; set; }
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
}
