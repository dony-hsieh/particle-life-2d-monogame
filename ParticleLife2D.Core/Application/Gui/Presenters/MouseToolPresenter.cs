using Microsoft.Extensions.DependencyInjection;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.MouseTool;
using ParticleLife2D.Core.MouseTool.Tools;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class MouseToolPresenter
{
    private readonly ICommandSender _appCommandSender;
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

    public IParticleAttractorTool ParticleAttractorTool => _mouseToolInvoker.ParticleAttractorTool;
    public IParticleRepellerTool ParticleRepellerTool => _mouseToolInvoker.ParticleRepellerTool;
    public IParticleTypeBrushTool ParticleTypeBrushTool => _mouseToolInvoker.ParticleTypeBrushTool;
    public IParticleBrushTool ParticleBrushTool => _mouseToolInvoker.ParticleBrushTool;

    public MouseToolPresenter(
        [FromKeyedServices(CommandHandlerServiceKey.App)] ICommandSender appCommandSender,
        MouseToolInvoker mouseToolInvoker)
    {
        _appCommandSender = appCommandSender;
        _mouseToolInvoker = mouseToolInvoker;
    }

    public void ChangeActiveTool(MouseToolType mouseToolType)
    {
        _appCommandSender.Send(new ChangeActiveMouseToolCommand(mouseToolType));
    }
}
