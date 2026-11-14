namespace ParticleLife2D.Core.Application;

public class AppState : IAppState
{
    public bool SpaceBorderVisible { get; set; }
    public bool PartitioningGridVisible { get; set; }

    public AppState()
    {
        SpaceBorderVisible = false;
        PartitioningGridVisible = false;
    }
}
