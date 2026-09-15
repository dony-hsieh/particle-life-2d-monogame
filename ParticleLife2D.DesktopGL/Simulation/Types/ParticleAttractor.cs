using Microsoft.Xna.Framework;

namespace ParticleLife2D.DesktopGL.Simulation.Types;

public class ParticleAttractor
{
    public Vector2 Position { get; set; }
    public float MinInteractionRadius { get; set; }
    public float MaxInteractionRadius { get; set; }
    public float AttractionFactor { get; set; }
    public int TargetParticleType { get; set; }

    public ParticleAttractor(Vector2 position,
                             float minInteractionRadius,
                             float maxInteractionRadius,
                             float attractionFactor)
    {
        Position = position;
        MinInteractionRadius = minInteractionRadius;
        MaxInteractionRadius = maxInteractionRadius;
        AttractionFactor = attractionFactor;
        TargetParticleType = -1;
    }
}
