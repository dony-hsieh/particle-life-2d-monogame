using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Extensions;
using ParticleLife2D.Core.MouseTools;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class MouseToolView : IGuiView
{
    private readonly struct MouseToolInfo(MouseToolType type, string name)
    {
        public MouseToolType Type { get; } = type;
        public string Name { get; } = name;
    }

    private readonly MouseToolPresenter _presenter;
    private readonly ParticleTypePopupPickerView _targetParticleTypePickerView;
    private readonly ParticleTypePopupPickerView _filterParticleTypePickerView;

    private readonly MouseToolInfo[] _mouseToolInfos = [
        new MouseToolInfo(MouseToolType.None, "None"),
        new MouseToolInfo(MouseToolType.ParticleAttractor, "Particle Attractor"),
        new MouseToolInfo(MouseToolType.ParticleRepeller, "Particle Repeller"),
        new MouseToolInfo(MouseToolType.ParticleTypeBrush, "Particle Type Brush"),
        new MouseToolInfo(MouseToolType.ParticleBrush, "Particle Brush"),
        new MouseToolInfo(MouseToolType.ParticleEraser, "Particle Eraser")
    ];

    private int _selectedToolInfoIndex;
    private MouseToolType _activeToolType;
    private float _effectRadius;

    private float _attractionForce;
    private float _repellingForce;
    private bool _useTypeFilter;
    private int _particleDrawingNumber;

    public MouseToolView(MouseToolPresenter presenter,
                         ParticleTypePopupPickerViewFactory particleTypePopupPickerViewFactory)
    {
        _presenter = presenter;
        _targetParticleTypePickerView = particleTypePopupPickerViewFactory.Create(
            "TargetParticleTypePicker", "Target Particle Type");
        _filterParticleTypePickerView = particleTypePopupPickerViewFactory.Create(
            "FilterParticleTypePicker", "Filter Particle Type", false);

        _selectedToolInfoIndex = 0;
        _activeToolType = MouseToolType.None;
    }

    public bool Render()
    {
        GetCurrentStates();

        // Mouse tool radio buttons
        if (ImGui.BeginCombo("Active Tool", _mouseToolInfos[_selectedToolInfoIndex].Name))
        {
            bool isSelected;
            for (int i = 0; i < _mouseToolInfos.Length; i++)
            {
                isSelected = _selectedToolInfoIndex == i;

                if (ImGui.Selectable(_mouseToolInfos[i].Name, isSelected))
                {
                    _selectedToolInfoIndex = i;
                    _presenter.ChangeActiveTool(_mouseToolInfos[i].Type);
                }

                if (isSelected)
                {
                    ImGui.SetItemDefaultFocus();
                }
            }

            ImGui.EndCombo();
        }

        ImGui.BeginDisabled(_selectedToolInfoIndex == 0);
        if (ImGui.Button("Deactivate"))
        {
            _selectedToolInfoIndex = 0;
            _presenter.ChangeActiveTool(_mouseToolInfos[0].Type);
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        ImGui.EndDisabled();
        ImGui.Spacing();

        ImGui.SeparatorText("Tool Settings");

        // Filter particle type picker
        if (_activeToolType == MouseToolType.ParticleTypeBrush)
        {
            if (ImGui.Checkbox("Use Particle Type Filter", ref _useTypeFilter))
            {
                _presenter.ParticleTypeBrushTool.UseFilter = _useTypeFilter;
            }
            ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

            if (_useTypeFilter)
            {
                if (_filterParticleTypePickerView.Render())
                {
                    _presenter.ParticleTypeBrushTool.FilterParticleType = _filterParticleTypePickerView.SelectedParticleType;
                }
            }
        }

        if (_activeToolType != MouseToolType.None)
        {
            // Target particle type picker
            if (_targetParticleTypePickerView.Render())
            {
                _presenter.TargetParticleType = _targetParticleTypePickerView.SelectedParticleType;
            }
            ImGui.Spacing();

            // Effect radius slider
            if (ImGui.SliderFloat("Effect Radius", ref _effectRadius, 10.0f, 300.0f, "%.0f", ImGuiSliderFlags.AlwaysClamp))
            {
                _presenter.EffectRadius = _effectRadius;
            }
            ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        }
        else
        {
            ImGui.TextDisabled("None");
        }

        // Separate settings
        if (_activeToolType == MouseToolType.ParticleAttractor)
        {
            if (ImGui.SliderFloat("Attraction Force", ref _attractionForce, 1.0f, 16.0f, "%.1f", ImGuiSliderFlags.AlwaysClamp))
            {
                _presenter.ParticleAttractorTool.AttractionForce = _attractionForce;
            }
            ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        }
        if (_activeToolType == MouseToolType.ParticleRepeller)
        {
            if (ImGui.SliderFloat("Repelling Force", ref _repellingForce, 1.0f, 16.0f, "%.1f", ImGuiSliderFlags.AlwaysClamp))
            {
                _presenter.ParticleRepellerTool.RepellingForce = _repellingForce;
            }
            ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        }
        if (_activeToolType == MouseToolType.ParticleBrush)
        {
            if (ImGui.SliderInt("Drawing Intensity", ref _particleDrawingNumber, 1, 16, ImGuiSliderFlags.AlwaysClamp))
            {
                _presenter.ParticleBrushTool.ParticleNumber = _particleDrawingNumber;
            }
            ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);
        }

        return false;
    }

    private void GetCurrentStates()
    {
        _activeToolType = _presenter.ActiveToolType;
        _effectRadius = _presenter.EffectRadius;
        _targetParticleTypePickerView.SetSelectedParticleType(_presenter.TargetParticleType);
        _filterParticleTypePickerView.SetSelectedParticleType(_presenter.ParticleTypeBrushTool.FilterParticleType);

        _attractionForce = _presenter.ParticleAttractorTool.AttractionForce;
        _repellingForce = _presenter.ParticleRepellerTool.RepellingForce;
        _useTypeFilter = _presenter.ParticleTypeBrushTool.UseFilter;
        _particleDrawingNumber = _presenter.ParticleBrushTool.ParticleNumber;
    }
}
