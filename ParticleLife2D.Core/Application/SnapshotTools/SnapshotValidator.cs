using ParticleLife2D.Core.Application.SnapshotTools.Results;
using ParticleLife2D.Core.FileIO.FileModels;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Application.SnapshotTools;

public class SnapshotValidator
{
    public static SnapshotValidationResult Validate(SnapshotZip snapshotZip)
    {
        List<SnapshotValidationError> errors = [];

        if (snapshotZip.SimulationSetting is SimulationSettingJson simulationSetting)
        {
            ValidateSimulationSetting(simulationSetting, errors);
        }

        if (snapshotZip.RuleParameter is RuleParameterJson ruleParameter)
        {
            ValidateRuleParameter(ruleParameter, errors);
        }

        if (snapshotZip.ParticleSnapshot is List<ParticleCsv> particles
            && snapshotZip.RuleParameter is not null)
        {
            ValidateParticleSnapshot(particles, snapshotZip.RuleParameter.TypeColors.Length, errors);
        }

        if (errors.Count == 0)
        {
            return SnapshotValidationResult.Valid();
        }

        errors.TrimExcess();
        return SnapshotValidationResult.Invalid(errors);
    }

    private static void ValidateSimulationSetting(SimulationSettingJson simulationSetting,
                                                  List<SnapshotValidationError> errorContainer)
    {
        string propertyPrefix = nameof(SnapshotZip.SimulationSetting);

        if (simulationSetting.TimeStepFactor < 0)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                "Cannot be negative.",
                $"{propertyPrefix}.{nameof(SimulationSettingJson.TimeStepFactor)}",
                simulationSetting.TimeStepFactor.ToString()));
        }

        if (simulationSetting.RepulsionFactor < 0)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                "Cannot be negative.",
                $"{propertyPrefix}.{nameof(SimulationSettingJson.RepulsionFactor)}",
                simulationSetting.RepulsionFactor.ToString()));
        }

        if (simulationSetting.VelocityDecayRatio < 0 || simulationSetting.VelocityDecayRatio > 1)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                "Should be between 0 and 1.",
                $"{propertyPrefix}.{nameof(SimulationSettingJson.VelocityDecayRatio)}",
                simulationSetting.VelocityDecayRatio.ToString()));
        }
    }

    private static void ValidateRuleParameter(RuleParameterJson ruleParameter,
                                              List<SnapshotValidationError> errorContainer)
    {
        string propertyPrefix = nameof(SnapshotZip.RuleParameter);

        // Validate type color array
        if (ruleParameter.TypeColors.Length == 0)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.InvalidArrayLength,
                "Array cannot be empty.",
                $"{propertyPrefix}.{nameof(RuleParameterJson.TypeColors)}"));
        }

        // Validate rule tables
        string attractionFactorsPropertyName =
            $"{propertyPrefix}.{nameof(RuleParameterJson.AttractionFactors)}";
        string minInteractionRadiiPropertyName =
            $"{propertyPrefix}.{nameof(RuleParameterJson.MinInteractionRadii)}";
        string maxInteractionRadiiPropertyName =
            $"{propertyPrefix}.{nameof(RuleParameterJson.MaxInteractionRadii)}";
        string densityWeightsPropertyName =
            $"{propertyPrefix}.{nameof(RuleParameterJson.DensityWeights)}";

        if (ruleParameter.MinInteractionRadii.LowerBound < 0)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                "Cannot be negative.",
                $"{minInteractionRadiiPropertyName}.{nameof(RuleTableJson.LowerBound)}",
                ruleParameter.MinInteractionRadii.LowerBound.ToString()));
        }
        if (ruleParameter.MinInteractionRadii.UpperBound < 0)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                "Cannot be negative.",
                $"{minInteractionRadiiPropertyName}.{nameof(RuleTableJson.UpperBound)}",
                ruleParameter.MinInteractionRadii.UpperBound.ToString()));
        }
        if (ruleParameter.MaxInteractionRadii.LowerBound < 0)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                "Cannot be negative.",
                $"{maxInteractionRadiiPropertyName}.{nameof(RuleTableJson.LowerBound)}",
                ruleParameter.MaxInteractionRadii.LowerBound.ToString()));
        }
        if (ruleParameter.MaxInteractionRadii.UpperBound < 0)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                "Cannot be negative.",
                $"{maxInteractionRadiiPropertyName}.{nameof(RuleTableJson.UpperBound)}",
                ruleParameter.MaxInteractionRadii.UpperBound.ToString()));
        }

        ValidateRuleTable(
            ruleParameter.AttractionFactors,
            attractionFactorsPropertyName,
            ruleParameter.TypeColors.Length,
            errorContainer);
        ValidateRuleTable(
            ruleParameter.MinInteractionRadii,
            minInteractionRadiiPropertyName,
            ruleParameter.TypeColors.Length,
            errorContainer);
        ValidateRuleTable(
            ruleParameter.MaxInteractionRadii,
            maxInteractionRadiiPropertyName,
            ruleParameter.TypeColors.Length,
            errorContainer);
        ValidateRuleTable(
            ruleParameter.DensityWeights,
            densityWeightsPropertyName,
            ruleParameter.TypeColors.Length,
            errorContainer);

        // Validate density thresholds
        string minDensityThresholdPropertyName =
            $"{propertyPrefix}.{nameof(RuleParameterJson.MinDensityThreshold)}";
        string maxDensityThresholdPropertyName =
            $"{propertyPrefix}.{nameof(RuleParameterJson.MaxDensityThreshold)}";

        if (ruleParameter.MinDensityThreshold < 0)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                "Cannot be negative.",
                minDensityThresholdPropertyName,
                ruleParameter.MinDensityThreshold.ToString()));
        }
        if (ruleParameter.MaxDensityThreshold < 0)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                "Cannot be negative.",
                maxDensityThresholdPropertyName,
                ruleParameter.MaxDensityThreshold.ToString()));
        }
        if (ruleParameter.MinDensityThreshold > ruleParameter.MaxDensityThreshold)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                $"Lower bound cannot be greater than upper bound. (Expected <= {ruleParameter.MaxDensityThreshold})",
                minDensityThresholdPropertyName,
                ruleParameter.MinDensityThreshold.ToString()));
        }
    }

    private static void ValidateRuleTable(RuleTableJson ruleTable,
                                          string ruleTablePropertyName,
                                          int typeColorArrayLength,
                                          List<SnapshotValidationError> errorContainer)
    {
        float lowerBound = (float)ruleTable.LowerBound!;
        float upperBound = (float)ruleTable.UpperBound!;
        int rowSize = ruleTable.ValueMatrix.GetLength(0);
        int colSize = ruleTable.ValueMatrix.GetLength(1);

        string matrixPropertyName =
            $"{ruleTablePropertyName}.{nameof(RuleTableJson.ValueMatrix)}";
        string lowerBoundPropertyName =
            $"{ruleTablePropertyName}.{nameof(RuleTableJson.LowerBound)}";

        if (rowSize != typeColorArrayLength || colSize != typeColorArrayLength)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.InvalidMatrixFormat,
                $"Both row and column length should be equal to {typeColorArrayLength}.",
                matrixPropertyName,
                $"{{Rows={rowSize}, Columns={colSize}}}"));
        }

        if (rowSize != colSize)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.InvalidMatrixFormat,
                "This is not a square matrix.",
                matrixPropertyName,
                $"{{Rows={rowSize}, Columns={colSize}}}"));
        }

        /*
         * If the relationship between the lower and upper bound is incorrect,
         * then there is no need to check the values within the matrix.
         */
        if (ruleTable.LowerBound > ruleTable.UpperBound)
        {
            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.ValueOutOfRange,
                $"Lower bound cannot be greater than upper bound. (Expected <= {ruleTable.UpperBound})",
                lowerBoundPropertyName,
                ruleTable.LowerBound.ToString()));
        }
        else
        {
            float value;
            for (int row = 0; row < rowSize; row++)
            {
                for (int col = 0; col < colSize; col++)
                {
                    value = ruleTable.ValueMatrix[row, col];
                    if (value < lowerBound || value > upperBound)
                    {
                        errorContainer.Add(new SnapshotValidationError(
                            SnapshotValidationErrorCode.ValueOutOfRange,
                            $"The value at [row={row},col={col}] is out of bounds. (Expected between {lowerBound} and {upperBound})",
                            $"{matrixPropertyName}[{row},{col}]",
                            value.ToString()));
                    }
                }
            }
        }
    }

    private static void ValidateParticleSnapshot(List<ParticleCsv> particles,
                                                 int typeColorArrayLength,
                                                 List<SnapshotValidationError> errorContainer)
    {
        List<int> errorIndices = [];
        List<int> errorTypeIds = [];
        int errorCount = 0;
        int index = 0;

        foreach (ParticleCsv p in particles)
        {
            // Records at most 100 errors
            if (errorCount >= 100)
            {
                break;
            }

            if (p.TypeId < 0 || p.TypeId >= typeColorArrayLength)
            {
                errorCount++;
                errorIndices.Add(index);
                errorTypeIds.Add(p.TypeId);
            }

            index++;
        }

        if (errorCount > 0)
        {
            string ellipsis = errorCount > 100 ? " ..." : "";
            string count = $"{errorCount}{(errorCount > 100 ? "+" : "")}";
            string message = $"There are {count} {nameof(ParticleCsv.TypeId)} fields out of range 0 to {typeColorArrayLength - 1}.";
            string property = $"{nameof(SnapshotZip.ParticleSnapshot)}[i].{nameof(ParticleCsv.TypeId)}"
                + $" (i={string.Join(',', errorIndices)}{ellipsis})";

            errorContainer.Add(new SnapshotValidationError(
                SnapshotValidationErrorCode.InvalidTypeId,
                message,
                property,
                $"{string.Join(',', errorTypeIds)}{ellipsis}"));
        }
    }
}
