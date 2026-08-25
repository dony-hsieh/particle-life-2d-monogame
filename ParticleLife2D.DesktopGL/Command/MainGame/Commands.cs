namespace ParticleLife2D.DesktopGL.Command.MainGame;

public sealed record ExitApplicationCommand : ICommand;

// Space border & partitioning grid
public sealed record ChangeSpaceBorderVisibleCommand(bool Visible) : ICommand;
public sealed record ChangePartitioningGridVisibleCommand(bool Visible) : ICommand;

// FpsOverlay
public sealed record ChangeFpsOverlayVisibleCommand(bool Visible) : ICommand;

// Camera
public sealed record ResetCameraViewportCommand : ICommand;
public sealed record ChangeCameraSettingsCommand(
    float ZoomSensitivity,
    float ZoomSmoothness,
    float PanningSmoothness) : ICommand;
