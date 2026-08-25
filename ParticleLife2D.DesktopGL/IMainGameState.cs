namespace ParticleLife2D.DesktopGL;

public interface IMainGameState
{
    public bool FpsOverlayVisible { get; }
    public bool SpaceBorderVisible { get; }
    public bool PartitioningGridVisible { get; }
    public float CameraZoomSensitivity { get; }
    public float CameraZoomSmoothness { get; }
    public float CameraPanningSmoothness { get; }
}
