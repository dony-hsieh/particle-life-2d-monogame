using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using NumVector2 = System.Numerics.Vector2;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class ParticleSettingView : IGuiView
{
    private readonly ParticleSettingPresenter _presenter;

    private int _particleTypeNumber;
    private int _particleNumber;
    private NumVector4[] _particleTypeColors;

    public ParticleSettingView(ParticleSettingPresenter presenter)
    {
        _presenter = presenter;
        _particleTypeColors = new NumVector4[_presenter.ParticleTypeNumber];
    }

    public bool Render()
    {
        GetCurrentStates();

        NumVector2 buttonSize = new(45, ImGui.GetFrameHeight());

        // Option of the number of particles
        ImGuiInputTextFlags flags = ImGuiInputTextFlags.CharsDecimal
            | ImGuiInputTextFlags.CharsNoBlank
            | ImGuiInputTextFlags.NoUndoRedo;
        ImGui.Text("Number of Particles");
        ImGui.InputInt("##ParticleNumber", ref _particleNumber, 0, flags);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            // Send change to presenter when the edits of InputInt are complete
            // (pressed "enter", "tab", or lost focus)
            _presenter.ChangeParticleNumber(_particleNumber);
        }
        ImGui.SameLine();
        if (ImGui.Button($"+250##AddParticles", buttonSize))
        {
            _presenter.IncreaseParticleNumber();
        }
        ImGui.SameLine();
        if (ImGui.Button($"-250##RemoveParticles", buttonSize))
        {
            _presenter.DecreaseParticleNumber();
        }
        ImGui.Spacing();

        // Option of the number of types
        ImGui.Text("Number of Types");
        ImGui.InputInt("##TypeNumber", ref _particleTypeNumber, 0, ImGuiInputTextFlags.ReadOnly);
        ImGui.SameLine();
        ImGui.BeginDisabled(_particleTypeNumber >= _presenter.MaxParticleTypeNumber);
        if (ImGui.Button("+1##AddType", buttonSize))
        {
            _presenter.AddParticleType();
        }
        ImGui.EndDisabled();
        ImGui.SameLine();
        ImGui.BeginDisabled(_particleTypeNumber <= 1);
        if (ImGui.Button("-1##RemoveType", buttonSize))
        {
            _presenter.RemoveParticleType();
        }
        ImGui.EndDisabled();
        ImGui.Spacing();

        // Randomize positions button
        if (ImGui.Button("Randomize Particles"))
        {
            _presenter.RandomizeParticles();
        }
        ImGui.Spacing();

        ImGui.SeparatorText("Type Color");

        // Randomize colors button
        if (ImGui.Button("Randomize Colors"))
        {
            _presenter.RandomizeParticleTypeColors();
        }
        // Particle type color editor
        for (int i = 0; i < _particleTypeColors.Length; i++)
        {
            if (ImGui.ColorEdit4($"Type_{i + 1}", ref _particleTypeColors[i], ImGuiColorEditFlags.NoAlpha))
            {
                _presenter.ChangeParticleTypeColor(i, in _particleTypeColors[i]);
            }
        }

        return false;
    }

    private void GetCurrentStates()
    {
        _particleTypeNumber = _presenter.ParticleTypeNumber;
        _particleNumber = _presenter.ParticleNumber;
        _presenter.GetParticleTypeColors(ref _particleTypeColors);
    }
}
