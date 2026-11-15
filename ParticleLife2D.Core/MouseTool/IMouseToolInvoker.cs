using ParticleLife2D.Core.MouseTool.Tools;

namespace ParticleLife2D.Core.MouseTool;

public interface IMouseToolInvoker
{
    public MouseToolType ActiveToolType { get; }
    public bool IsToolApplicable { get; }
    public bool IsToolActive { get; }

    public IParticleAttractorTool ParticleAttractorTool { get; }
    public IParticleRepellerTool ParticleRepellerTool { get; }
    public IParticleTypeBrushTool ParticleTypeBrushTool { get; }
    public IParticleBrushTool ParticleBrushTool { get; }

    public float EffectRadius { get; set; }
    public int TargetParticleType { get; set; }
}
