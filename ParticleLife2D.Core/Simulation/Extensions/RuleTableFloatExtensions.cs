using ParticleLife2D.Core.Simulation.Collections;
using System;

namespace ParticleLife2D.Core.Simulation.Extensions;

public static class RuleTableFloatExtensions
{
    extension(RuleTableFloat ruleTable)
    {
        public void RandomizeValues()
        {
            for (int row = 0; row < ruleTable.FieldCount; row++)
            {
                for (int col = 0; col < ruleTable.FieldCount; col++)
                {
                    ruleTable[row, col] = (float)Random.Shared.NextDouble(
                        ruleTable.LowerBound,
                        ruleTable.UpperBound);
                }
            }
        }

        public void RandomizeExtendedSpace(int fieldCountIncrement)
        {
            if (fieldCountIncrement <= 0) { return; }

            int oldFieldCount = ruleTable.FieldCount - fieldCountIncrement;

            for (int row = 0; row < ruleTable.FieldCount; row++)
            {
                for (int col = 0; col < ruleTable.FieldCount; col++)
                {
                    if (row >= oldFieldCount || col >= oldFieldCount)
                    {
                        ruleTable[row, col] = (float)Random.Shared.NextDouble(
                            ruleTable.LowerBound,
                            ruleTable.UpperBound);
                    }
                }
            }
        }

        /// <summary>
        /// Fill a RuleTable according to the following rules:<br/><br/>
        ///   <code>
        ///   RuleTable[i, j] = (i == j) ? a : b
        ///   </code>
        /// </summary>
        public void DiagonallyFill(float a, float b)
        {
            for (int row = 0; row < ruleTable.FieldCount; row++)
            {
                for (int col = 0; col < ruleTable.FieldCount; col++)
                {
                    ruleTable[row, col] = (row == col) ? a : b;
                }
            }
        }
    }
}
