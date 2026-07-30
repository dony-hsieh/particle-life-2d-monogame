using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using System.Numerics;

namespace ParticleLife2D.DesktopGL.Gui.Components;

public class ControlPanel : IGuiComponent
{
    private readonly Vector2 _windowSize = new(400, 600);
    private readonly string _title = "Control Panel";
    private readonly ControlPanelPresenter _presenter;
    private readonly RuleTableComponent _ruleTableComponent;

    public ControlPanel(ControlPanelPresenter presenter, RuleTableComponent ruleTableComponent)
    {
        _presenter = presenter;
        _ruleTableComponent = ruleTableComponent;
    }

    public void Render()
    {
        ImGui.SetNextWindowSize(_windowSize, ImGuiCond.Once);

        ImGui.Begin(_title);

        if (ImGui.CollapsingHeader("header1", ImGuiTreeNodeFlags.DefaultOpen))
        {
            _ruleTableComponent.Render();
        }

        ImGui.End();
    }
}
