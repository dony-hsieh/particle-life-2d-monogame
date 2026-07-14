using Microsoft.Xna.Framework;
using System;
using System.Text;

namespace ParticleLife2D.DesktopGL.Simulation.Types;

public class Particle
{
    public int TypeId { get; set; }
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    public float LocalDensity { get; set; }

    public Particle(int particleType, Vector2 position, Vector2 velocity, int particleTypesCount)
    {
        TypeId = particleType;
        Position = position;
        Velocity = velocity;
        LocalDensity = 0.0f;
    }
}
