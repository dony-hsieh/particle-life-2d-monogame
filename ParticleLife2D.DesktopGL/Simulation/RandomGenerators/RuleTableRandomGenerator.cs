using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using System;

namespace ParticleLife2D.DesktopGL.Simulation.RandomGenerators;

public class RuleTableRandomGenerator
{
    public void RandomizeValues(RuleTableFloat ruleTable)
    {
        for (int row = 0; row < ruleTable.FieldCount; row++)
        {
            for (int col = 0; col < ruleTable.FieldCount; col++)
            {
                ruleTable[row, col] = (float)Random.Shared.NextDouble(ruleTable.LowerBound, ruleTable.UpperBound);
            }
        }
    }

    public void RandomizeExtendedSpace(RuleTableFloat ruleTable, int fieldCountIncrement)
    {
        if (fieldCountIncrement <= 0) { return; }

        int oldFieldCount = ruleTable.FieldCount - fieldCountIncrement;

        for (int row = 0; row < ruleTable.FieldCount; row++)
        {
            for (int col = 0; col < ruleTable.FieldCount; col++)
            {
                if (row >= oldFieldCount || col >= oldFieldCount)
                {
                    ruleTable[row, col] = (float)Random.Shared.NextDouble(ruleTable.LowerBound, ruleTable.UpperBound);
                }
            }
        }
    }
}
