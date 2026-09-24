namespace ParticleLife2D.Core.Application;

public interface IAppState
{
    public bool FpsOverlayVisible { get; }
    public bool SpaceBorderVisible { get; }
    public bool PartitioningGridVisible { get; }
    public float CameraZoomSensitivity { get; }
    public float CameraZoomSmoothness { get; }
    public float CameraPanningSmoothness { get; }
}
