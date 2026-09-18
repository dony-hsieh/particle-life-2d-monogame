using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Application.Gui.Presenters;
using ParticleLife2D.DesktopGL.MouseTools;

namespace ParticleLife2D.DesktopGL.Application.Gui.Views;

public class MouseToolView : IGuiView
{
    private readonly MouseToolPresenter _presenter;
    private readonly ParticleTypePopupPickerView _targetParticleTypePickerView;
    private readonly ParticleTypePopupPickerView _filterParticleTypePickerView;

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

        _activeToolType = MouseToolType.None;
    }

    public void Render()
    {
        GetCurrentStates();

        // Mouse tool radio buttons
        if (ImGui.RadioButton("Disabled", _activeToolType == MouseToolType.None))
        {
            _presenter.ChangeActiveTool(MouseToolType.None);
        }
        if (ImGui.RadioButton("Particle Attractor", _activeToolType == MouseToolType.ParticleAttractor))
        {
            _presenter.ChangeActiveTool(MouseToolType.ParticleAttractor);
        }
        if (ImGui.RadioButton("Particle Repeller", _activeToolType == MouseToolType.ParticleRepeller))
        {
            _presenter.ChangeActiveTool(MouseToolType.ParticleRepeller);
        }
        if (ImGui.RadioButton("Particle Type Brush", _activeToolType == MouseToolType.ParticleTypeBrush))
        {
            _presenter.ChangeActiveTool(MouseToolType.ParticleTypeBrush);
        }
        if (ImGui.RadioButton("Particle Brush", _activeToolType == MouseToolType.ParticleBrush))
        {
            _presenter.ChangeActiveTool(MouseToolType.ParticleBrush);
        }
        if (ImGui.RadioButton("Particle Eraser", _activeToolType == MouseToolType.ParticleEraser))
        {
            _presenter.ChangeActiveTool(MouseToolType.ParticleEraser);
        }
        ImGui.Spacing();

        ImGui.SeparatorText("Tool Settings");

        // Filter particle type picker
        if (_activeToolType == MouseToolType.ParticleTypeBrush)
        {
            if (ImGui.Checkbox("Use Particle Type FIlter", ref _useTypeFilter))
            {
                _presenter.ParticleTypeBrushTool.UseFilter = _useTypeFilter;
            }

            if (_useTypeFilter)
            {
                _filterParticleTypePickerView.Render();
                if (_filterParticleTypePickerView.SelectedParticleTypeChanged)
                {
                    _presenter.ParticleTypeBrushTool.FilterParticleType = _filterParticleTypePickerView.SelectedParticleType;
                }
            }
        }

        if (_activeToolType != MouseToolType.None)
        {
            // Target particle type picker
            _targetParticleTypePickerView.Render();
            if (_targetParticleTypePickerView.SelectedParticleTypeChanged)
            {
                _presenter.TargetParticleType = _targetParticleTypePickerView.SelectedParticleType;
            }
            ImGui.Spacing();

            // Effect radius slider
            if (ImGui.SliderFloat("Effect Radius", ref _effectRadius, 5.0f, 300.0f, "%.0f", ImGuiSliderFlags.AlwaysClamp))
            {
                _presenter.EffectRadius = _effectRadius;
            }
        }

        // Separate settings
        if (_activeToolType == MouseToolType.ParticleAttractor)
        {
            if (ImGui.SliderFloat("Attraction Force", ref _attractionForce, 1.0f, 16.0f, "%.1f", ImGuiSliderFlags.AlwaysClamp))
            {
                _presenter.ParticleAttractorTool.AttractionForce = _attractionForce;
            }
        }
        if (_activeToolType == MouseToolType.ParticleRepeller)
        {
            if (ImGui.SliderFloat("Repelling Force", ref _repellingForce, 1.0f, 16.0f, "%.1f", ImGuiSliderFlags.AlwaysClamp))
            {
                _presenter.ParticleRepellerTool.RepellingForce = _repellingForce;
            }
        }
        if (_activeToolType == MouseToolType.ParticleBrush)
        {
            if (ImGui.SliderInt("Drawing Intensity", ref _particleDrawingNumber, 1, 16, ImGuiSliderFlags.AlwaysClamp))
            {
                _presenter.ParticleBrushTool.ParticleNumber = _particleDrawingNumber;
            }
        }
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
