using Hexa.NET.ImGui;
using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.DesktopGL.Gui.Components;

public class ControlPanel : IGuiComponent
{
    private readonly NumVector2 _windowSize = new(400, 600);
    private readonly string _title = "Control Panel";
    private readonly ControlPanelPresenter _presenter;
    private readonly RuleTableComponent _attractionFactorComponent;

    public ControlPanel(ControlPanelPresenter presenter)
    {
        _presenter = presenter;

        Color[] afColorStops = [
            new Color(255, 0, 0),
            new Color(0, 0, 255)];

        _attractionFactorComponent = new RuleTableComponent(
            new RuleTablePresenter(_presenter.SpaceRef.ParticleTypeCollection, _presenter.SpaceRef.AttractionFactors),
            300, 300,
            new ColorScaleMapping(afColorStops, 31));
    }

    public void Render()
    {
        ImGui.SetNextWindowSize(_windowSize, ImGuiCond.Once);

        ImGui.Begin(_title);

        if (ImGui.CollapsingHeader("header1", ImGuiTreeNodeFlags.DefaultOpen))
        {
            _attractionFactorComponent.Render();
        }

        ImGui.End();
    }
}
