using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MouseTool;

namespace ParticleLife2D.Core.Application;

public sealed record ExitApplicationCommand : ICommand;

// Space border & partitioning grid
public sealed record ChangeSpaceBorderVisibleCommand(bool Visible) : ICommand;
public sealed record ChangePartitioningGridVisibleCommand(bool Visible) : ICommand;

// Camera
public sealed record ResetCameraViewportCommand : ICommand;
public sealed record ResetCameraSettingsCommand : ICommand;
public sealed record ChangeCameraSettingsCommand(
    float ZoomSensitivity,
    float ZoomSmoothness,
    float PanningSmoothness) : ICommand;

// MouseTool
public sealed record ChangeActiveMouseToolCommand(MouseToolType MouseToolType) : ICommand;

// File IO
public sealed record SaveSnapshotZipCommand(
    string SnapshotName,
    string SnapshotDescription,
    bool ContainsRuleParameter,
    bool ContainsSimulationSetting,
    bool ContainsParticleSnapshot) : ICommand;
public sealed record LoadSnapshotZipCommand(string Filepath) : ICommand;
public sealed record LoadSnapshotPreviewCommand(string Filepath) : ICommand;
public sealed record ListSnapshotFileInfosCommand : ICommand;
public sealed record SnapshotZipLoaderModalClosed : ICommand;
public sealed record SnapshotZipSaverModalClosed : ICommand;
