using System.Text.Json.Serialization;

namespace ParticleLife2D.Core.FileIO.FileModels;

public class RuleTableJson
{
    [JsonConverter(typeof(FloatMatrixConverter))]
    public required float[,] ValueMatrix { get; set; }

    /// <remarks>
    /// You can set this value to null if you want to hide this property from the output file.
    /// </remarks>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public float? LowerBound { get; set; }

    /// <remarks>
    /// You can set this value to null if you want to hide this property from the output file.
    /// </remarks>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public float? UpperBound { get; set; }
}
