namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public interface IReadOnlyRuleTableFloat
{
    public int FieldCount { get; }
    public int ValueCapacity { get; }
    
    public float UpperBound { get; }
    public float LowerBound { get; }
    public float Max { get; }
    public float Min { get; }
    public float Sum { get; }

    public float this[int rowFieldIndex, int colFieldIndex] { get; }
    public float GetNormalizedValue(int rowFieldIndex, int colFieldIndex);
}
