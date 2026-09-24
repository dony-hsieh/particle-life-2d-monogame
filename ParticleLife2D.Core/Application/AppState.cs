using ParticleLife2D.Core.MonoGameCore;

namespace ParticleLife2D.Core.Application;

public class AppState : IAppState
{
    private readonly Camera2D _camera;

    public bool FpsOverlayVisible { get; set; }
    public bool SpaceBorderVisible { get; set; }
    public bool PartitioningGridVisible { get; set; }
    public float CameraZoomSensitivity => _camera.ZoomSensitivity;
    public float CameraZoomSmoothness => _camera.ZoomSmoothness;
    public float CameraPanningSmoothness => _camera.PanningSmoothness;

    public AppState(Camera2D camera)
    {
        _camera = camera;
    }
}
