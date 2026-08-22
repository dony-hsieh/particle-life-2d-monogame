namespace ParticleLife2D.DesktopGL.Command.MainGame;

public sealed record ChangeFpsVisibleCommand(bool Visible) : ICommand;

public sealed record ResetCameraViewportCommand : ICommand;
