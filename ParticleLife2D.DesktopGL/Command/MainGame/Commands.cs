namespace ParticleLife2D.DesktopGL.Command.MainGame;

public sealed record ExitApplicationCommand : ICommand;

// FpsOverlay
public sealed record ChangeFpsVisibleCommand(bool Visible) : ICommand;

// Camera
public sealed record ResetCameraViewportCommand : ICommand;
