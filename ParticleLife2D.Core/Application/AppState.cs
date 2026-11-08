namespace ParticleLife2D.Core.Application;

public class AppState : IAppState
{
    public bool FpsOverlayVisible { get; set; }
    public bool SpaceBorderVisible { get; set; }
    public bool PartitioningGridVisible { get; set; }

    public AppState()
    {
        FpsOverlayVisible = true;
        SpaceBorderVisible = false;
        PartitioningGridVisible = false;
    }
}
