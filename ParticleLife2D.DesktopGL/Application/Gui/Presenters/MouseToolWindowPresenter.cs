using ParticleLife2D.DesktopGL.MouseTools;

namespace ParticleLife2D.DesktopGL.Application.Gui.Presenters;

public class MouseToolWindowPresenter
{
    private readonly MouseToolInvoker _mouseToolInvoker;

    public float EffectRadius
    {
        get => _mouseToolInvoker.EffectRadius;
        set => _mouseToolInvoker.EffectRadius = value;
    }
    public int TargetParticleType
    {
        get => _mouseToolInvoker.TargetParticleType;
        set => _mouseToolInvoker.TargetParticleType = value;
    }

    public MouseToolType ActiveToolType => _mouseToolInvoker.ActiveToolType;
    public ParticleAttractorTool ParticleAttractorTool => _mouseToolInvoker.ParticleAttractorTool;
    public ParticleRepellerTool ParticleRepellerTool => _mouseToolInvoker.ParticleRepellerTool;
    public ParticleTypeBrushTool ParticleTypeBrushTool => _mouseToolInvoker.ParticleTypeBrushTool;
    public ParticleBrushTool ParticleBrushTool => _mouseToolInvoker.ParticleBrushTool;
    public ParticleEraserTool ParticleEraserTool => _mouseToolInvoker.ParticleEraserTool;

    public MouseToolWindowPresenter(MouseToolInvoker mouseToolInvoker)
    {
        _mouseToolInvoker = mouseToolInvoker;
    }

    public void ChangeActiveTool(MouseToolType mouseToolType)
    {
        _mouseToolInvoker.SetActiveTool(mouseToolType);
    }
}
