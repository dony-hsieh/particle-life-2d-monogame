using ParticleLife2D.DesktopGL.MonoGameCore;

namespace ParticleLife2D.DesktopGL;

public class MainGameState : IMainGameState
{
    private readonly Camera2D _camera;

    public bool FpsOverlayVisible { get; set; }
    public bool SpaceBorderVisible { get; set; }
    public bool PartitioningGridVisible { get; set; }
    public float CameraZoomSensitivity => _camera.ZoomSensitivity;
    public float CameraZoomSmoothness => _camera.ZoomSmoothness;
    public float CameraPanningSmoothness => _camera.PanningSmoothness;

    public MainGameState(Camera2D camera)
    {
        _camera = camera;
    }
}
