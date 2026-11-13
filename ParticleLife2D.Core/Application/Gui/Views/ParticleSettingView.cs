using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Extensions;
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

        NumVector2 amountBtnSize = ImGui.CalcTextSize("+-000") + 2 * ImGui.GetStyle().FramePadding;

        // Randomize particles button
        if (ImGui.Button("Randomize Particles"))
        {
            _presenter.RandomizeParticles();
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.Spacing();

        // Option of the number of particles
        ImGui.Text("Number of Particles");
        ImGui.InputInt(
            "##ParticleNumber",
            ref _particleNumber,
            0,
            ImGuiInputTextFlags.CharsDecimal | ImGuiInputTextFlags.CharsNoBlank | ImGuiInputTextFlags.NoUndoRedo);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            // Send change to presenter when the edits of InputInt are complete
            // (pressed "enter", "tab", or lost focus)
            _presenter.ChangeParticleNumber(_particleNumber);
        }
        ImGui.SameLine();
        if (ImGui.Button($"+250##AddParticles", amountBtnSize))
        {
            _presenter.IncreaseParticleNumber();
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.SameLine();
        if (ImGui.Button($"-250##RemoveParticles", amountBtnSize))
        {
            _presenter.DecreaseParticleNumber();
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.Spacing();

        // Option of the number of types
        ImGui.Text("Number of Types");
        ImGui.InputInt(
            "##TypeNumber",
            ref _particleTypeNumber,
            0,
            ImGuiInputTextFlags.ReadOnly | ImGuiInputTextFlags.NoUndoRedo);
        ImGui.SameLine();
        ImGui.BeginDisabled(_particleTypeNumber >= _presenter.MaxParticleTypeNumber);
        if (ImGui.Button("+1##AddType", amountBtnSize))
        {
            _presenter.AddParticleType();
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.EndDisabled();
        ImGui.SameLine();
        ImGui.BeginDisabled(_particleTypeNumber <= 1);
        if (ImGui.Button("-1##RemoveType", amountBtnSize))
        {
            _presenter.RemoveParticleType();
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.EndDisabled();
        ImGui.Spacing();

        ImGui.SeparatorText("Type Color");

        // Randomize colors button
        if (ImGui.Button("Randomize Colors"))
        {
            _presenter.RandomizeParticleTypeColors();
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.Spacing();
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
