using System;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Application.SnapshotTools.Results;

public class SnapshotValidationResult
{
    private List<SnapshotValidationError>? _errors;

    public bool IsValid { get; }
    public IReadOnlyList<SnapshotValidationError>? Errors => _errors;

    protected SnapshotValidationResult(bool isValid, List<SnapshotValidationError>? errors)
    {
        IsValid = isValid;
        _errors = errors;
    }

    public static SnapshotValidationResult Valid()
    {
        return new SnapshotValidationResult(true, null);
    }

    public static SnapshotValidationResult Invalid(List<SnapshotValidationError> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        return new SnapshotValidationResult(false, errors);
    }
}
