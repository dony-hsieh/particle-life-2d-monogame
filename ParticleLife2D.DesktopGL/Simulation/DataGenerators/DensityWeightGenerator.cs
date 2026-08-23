using ParticleLife2D.DesktopGL.Simulation.Collections;

namespace ParticleLife2D.DesktopGL.Simulation.DataGenerators;

public class DensityWeightGenerator
{
    public void CreateDefault(RuleTableFloat densityWeights)
    {
        for (int row = 0; row < densityWeights.FieldCount; row++)
        {
            for (int col = 0; col < densityWeights.FieldCount; col++)
            {
                if (row == col)
                {
                    densityWeights[row, col] = 1.0f;
                    continue;
                }

                densityWeights[row, col] = 0.5f;
            }
        }
    }
}
