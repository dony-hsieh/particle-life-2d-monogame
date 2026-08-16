using Hexa.NET.ImGui;
using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using NumVector2 = System.Numerics.Vector2;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.DesktopGL.Gui.Components;

public class ControlPanel : IGuiComponent
{
    private readonly ControlPanelPresenter _presenter;
    private readonly RuleTableComponent _attractionFactorComponent;
    private readonly RuleTableComponent _minRadiusComponent;
    private readonly RuleTableComponent _maxRadiusComponent;

    private NumVector2 _windowSize = new(400, 800);
    private NumVector2 _windowPos = new(10, 40);
    private readonly string _sliderFloatFmt = "%.3f";

    private bool _simulationPlaying;
    private bool _wrappedBoundary;
    private float _timeStepFactor;
    private float _repulsionFactor;
    private float _velocityDecayRatio;
    private int _particleTypeNumber;
    private int _particleNumber;
    private NumVector4[] _particleTypeColors;

    public ControlPanel(ControlPanelPresenter presenter, NumVector2 position, NumVector2 size)
    {
        _presenter = presenter;
        _windowPos = position;
        _windowSize = size;

        Color[] afColorStops = [new Color(255, 0, 0), new Color(0, 0, 255)];
        Color[] radiusColorStops = [new Color(255, 165, 0), new Color(0, 90, 255)];

        _attractionFactorComponent = new RuleTableComponent(
            presenter: new RuleTablePresenter(
                presenter.Space.ParticleTypes,
                presenter.Space.AttractionFactors,
                presenter.Space.CommandDispatcher,
                new ColorScaleMapping(afColorStops, 31)),
            tableSize: new NumVector2(300, 300),
            label: "Attraction Factor");

        _minRadiusComponent = new RuleTableComponent(
            presenter: new RuleTablePresenter(
                presenter.Space.ParticleTypes,
                presenter.Space.MinInteractionRadii,
                presenter.Space.CommandDispatcher,
                new ColorScaleMapping(radiusColorStops, 31)),
            tableSize: new NumVector2(300, 300),
            label: "Min. Interaction Radius");

        _maxRadiusComponent = new RuleTableComponent(
            presenter: new RuleTablePresenter(
                presenter.Space.ParticleTypes,
                presenter.Space.MaxInteractionRadii,
                presenter.Space.CommandDispatcher,
                new ColorScaleMapping(radiusColorStops, 31)),
            tableSize: new NumVector2(300, 300),
            label: "Max. Interaction Radius");

        _particleTypeColors = new NumVector4[_presenter.ParticleTypeNumber];
    }

    public void Render()
    {
        GetCurrentStates();

        ImGui.SetNextWindowSize(_windowSize, ImGuiCond.Once);
        ImGui.SetNextWindowPos(_windowPos, ImGuiCond.Once);

        ImGui.Begin("Control Panel");

        // Simulation settings
        if (ImGui.CollapsingHeader("Simulation Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            RenderSimulationSettings();
        }

        // Particle settings
        if (ImGui.CollapsingHeader("Particle Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            RenderParticleSettings();
        }

        // Rule table settings (attraction factor, interaction radius)
        if (ImGui.CollapsingHeader("Rule Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            if (ImGui.BeginTabBar("Tab"))
            {
                if (ImGui.BeginTabItem("Attraction"))
                {
                    _attractionFactorComponent.Render();
                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("Min. Radius"))
                {
                    _minRadiusComponent.Render();
                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("Max. Radius"))
                {
                    _maxRadiusComponent.Render();
                    ImGui.EndTabItem();
                }

                ImGui.EndTabBar();
            }
        }

        ImGui.End();
    }

    private void GetCurrentStates()
    {
        _simulationPlaying = _presenter.SimulationPlaying;
        _wrappedBoundary = _presenter.SpaceWrappedBoundary;
        _timeStepFactor = _presenter.TimeStepFactor;
        _repulsionFactor = _presenter.RepulsionFactor;
        _velocityDecayRatio = _presenter.VelocityDecayRatio;
        _particleTypeNumber = _presenter.ParticleTypeNumber;
        _particleNumber = _presenter.ParticleNumber;
        _presenter.GetParticleTypeColors(ref _particleTypeColors);
    }

    private void RenderSimulationSettings()
    {
        bool settingChanged = false;

        // Play & pause buttons
        ImGui.BeginDisabled(_simulationPlaying);
        if (ImGui.Button("Play >"))
        {
            _simulationPlaying = true;
            settingChanged = true;
        }
        ImGui.EndDisabled();
        ImGui.SameLine();
        ImGui.BeginDisabled(!_simulationPlaying);
        if (ImGui.Button("Pause ||"))
        {
            _simulationPlaying = false;
            settingChanged = true;
        }
        ImGui.EndDisabled();

        // Option of time step factor
        if (ImGui.SliderFloat("Time Step", ref _timeStepFactor, 1.0f, 60.0f, _sliderFloatFmt))
        {
            settingChanged = true;
        }

        // Option of repulsion factor
        if (ImGui.SliderFloat("Repulsion", ref _repulsionFactor, 0.0f, 10.0f, _sliderFloatFmt))
        {
            settingChanged = true;
        }

        // Option of friction factor
        if (ImGui.SliderFloat("Velocity Decay", ref _velocityDecayRatio, 0.0f, 1.0f, _sliderFloatFmt))
        {
            settingChanged = true;
        }

        // Option of wrapped boundary
        if (ImGui.Checkbox("Wrapped Boundary", ref _wrappedBoundary))
        {
            settingChanged = true;
        }

        if (settingChanged)
        {
            SimulationSettingChange change = new()
            {
                SimulationPlaying = _simulationPlaying,
                WrappedBoundary = _wrappedBoundary,
                TimeStepFactor = _timeStepFactor,
                RepulsionFactor = _repulsionFactor,
                VelocityDecayRatio = _velocityDecayRatio
            };
            _presenter.ChangeSimulationSettings(in change);
        }
    }

    private void RenderParticleSettings()
    {
        NumVector2 buttonSize = new(45, ImGui.GetFrameHeight());
        string changeStepString = _presenter.ParticleNumberChangeStep.ToString();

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
        if (ImGui.Button($"+{changeStepString}##AddParticles", buttonSize))
        {
            _presenter.IncreaseParticleNumberByStep();
        }
        ImGui.SameLine();
        if (ImGui.Button($"-{changeStepString}##RemoveParticles", buttonSize))
        {
            _presenter.DecreaseParticleNumberByStep();
        }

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

        // Particle type color editor
        ImGui.Text("Color of Types");
        for (int i = 0; i < _particleTypeColors.Length; i++)
        {
            if (ImGui.ColorEdit4($"Type_{i + 1}", ref _particleTypeColors[i], ImGuiColorEditFlags.NoAlpha))
            {
                _presenter.ChangeParticleTypeColor(i, in _particleTypeColors[i]);
            }
        }
    }
}
