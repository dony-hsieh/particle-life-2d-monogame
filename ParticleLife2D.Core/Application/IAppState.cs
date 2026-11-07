namespace ParticleLife2D.Core.Application;

public interface IAppState
{
    public AppDataPaths AppDataPaths { get; }

    public bool FpsOverlayVisible { get; }
    public bool SpaceBorderVisible { get; }
    public bool PartitioningGridVisible { get; }

    public float CameraZoomSensitivity { get; }
    public float CameraZoomSmoothness { get; }
    public float CameraPanningSmoothness { get; }

    public ISnapshotIOState SnapshotIOState { get; }
}
