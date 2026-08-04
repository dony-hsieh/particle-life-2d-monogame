using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using System.Numerics;

namespace ParticleLife2D.DesktopGL.Gui.Components;

class TypeColorComponent : IGuiComponent
{
    private readonly TypeColorPresenter _presenter;

    private Vector4[] _colorVectors;

    public TypeColorComponent(TypeColorPresenter presenter)
    {
        _presenter = presenter;

        _colorVectors = new Vector4[_presenter.TypeCount];
        _presenter.GetColorVectors(_colorVectors);
    }

    public void Render()
    {
        int typeCount = _presenter.TypeCount;
        if (_colorVectors.Length != typeCount)
        {
            _colorVectors = new Vector4[typeCount];
            _presenter.GetColorVectors(_colorVectors);
        }

        // Colors of types
        ImGui.LabelText("Type", "Colors of types");
        for (int i = 0; i < _colorVectors.Length; i++)
        {
            // Color editor and its changing event
            if (ImGui.ColorEdit4($"type_{i}", ref _colorVectors[i], ImGuiColorEditFlags.NoAlpha))
            {
                _presenter.ChangeColor(i, in _colorVectors[i]);
            }
        }
    }
}
