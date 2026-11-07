namespace ParticleLife2D.Core.Simulation.Collections;

public interface IReadOnlyRuleTableFloat
{
    public int FieldCount { get; }
    public int Capacity { get; }
    
    public float UpperBound { get; }
    public float LowerBound { get; }

    public float this[int rowFieldIndex, int colFieldIndex] { get; }
    public float GetNormalizedValue(int rowFieldIndex, int colFieldIndex);
    public float GetMax();
    public float GetMin();
    public float GetSum();
    public float[,] GetValueMatrix();
}
