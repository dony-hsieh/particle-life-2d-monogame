using Hexa.NET.ImGui;
using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.DesktopGL.Gui.Components;

public class ControlPanel : IGuiComponent
{
    private NumVector2 _windowSize = new(400, 800);
    private NumVector2 _windowPos = new(10, 40);
    private readonly string _sliderFloatFmt = "%.3f";
    private readonly ControlPanelPresenter _presenter;
    private readonly RuleTableComponent _attractionFactorComponent;
    private readonly TypeColorComponent _typeColorComponent;

    private bool _wrappedBoundary;
    private float _timeStepFactor;
    private float _repulsionFactor;
    private float _velocityDecayRatio;
    private int _typeNumber;
    private int _particleNumber;

    public ControlPanel(ControlPanelPresenter presenter)
    {
        _presenter = presenter;

        Color[] afColorStops = [
            new Color(255, 0, 0),
            new Color(0, 0, 255)];

        _attractionFactorComponent = new RuleTableComponent(
            presenter: new RuleTablePresenter(
                _presenter.Space.ParticleTypes,
                _presenter.Space.AttractionFactors,
                new ColorScaleMapping(afColorStops, 31)),
            tableSize: 300,
            label: "Attraction Factor");

        _typeColorComponent = new TypeColorComponent(
            new TypeColorPresenter(_presenter.Space.ParticleTypes));

        _wrappedBoundary = _presenter.IsSpaceBoundaryWrapped;
        _timeStepFactor = _presenter.TimeStepFactor;
        _repulsionFactor = _presenter.RepulsionFactor;
        _velocityDecayRatio = _presenter.VelocityDecayRatio;
        _typeNumber = _presenter.ParticleTypeNumber;
        _particleNumber = _presenter.ParticleNumber;
    }

    public void Render()
    {
        bool isSimulationPlaying = _presenter.IsSimulationPlaying;

        ImGui.SetNextWindowSize(_windowSize, ImGuiCond.Once);
        ImGui.SetNextWindowPos(_windowPos, ImGuiCond.Once);

        ImGui.Begin("Control Panel");

        // The section of simulation control
        if (ImGui.CollapsingHeader("Simulation Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            // Play & pause buttons
            ImGui.BeginDisabled(isSimulationPlaying);
            if (ImGui.Button("Play >"))
            {
                _presenter.SetSimulationPlayState(true);
            }
            ImGui.EndDisabled();
            ImGui.SameLine();
            ImGui.BeginDisabled(!isSimulationPlaying);
            if (ImGui.Button("Pause ||"))
            {
                _presenter.SetSimulationPlayState(false);
            }
            ImGui.EndDisabled();

            // Option of time step factor
            if (ImGui.SliderFloat("Time Step Factor", ref _timeStepFactor, 1.0f, 60.0f, _sliderFloatFmt))
            {
                _presenter.ChangeTimeStepFactor(_timeStepFactor);
            }

            // Option of repulsion factor
            if (ImGui.SliderFloat("Repulsion Factor", ref _repulsionFactor, 0.0f, 10.0f, _sliderFloatFmt))
            {
                _presenter.ChangeRepulsionFactor(_repulsionFactor);
            }

            // Option of friction factor
            if (ImGui.SliderFloat("Vel. Decay Ratio", ref _velocityDecayRatio, 0.0f, 1.0f, _sliderFloatFmt))
            {
                _presenter.ChangeVelocityDecayRatio(_velocityDecayRatio);
            }

            // Option of wrapped boundary
            if (ImGui.Checkbox("Wrapped Boundary", ref _wrappedBoundary))
            {
                _presenter.SetSpaceBoundaryWrapped(_wrappedBoundary);
            }
        }

        // Particle settings
        if (ImGui.CollapsingHeader("Particle Settings", ImGuiTreeNodeFlags.DefaultOpen))
        {
            NumVector2 buttonSize = new(20, ImGui.GetFrameHeight());

            // Number of particles
            ImGuiInputTextFlags flags = ImGuiInputTextFlags.CharsDecimal
                | ImGuiInputTextFlags.CharsNoBlank
                | ImGuiInputTextFlags.NoUndoRedo;
            ImGui.Text("Number of Particles");
            if (ImGui.InputInt("##ParticleNumber", ref _particleNumber, 0, flags))
            {
                _presenter.SetParticleNumber(_particleNumber);
                _particleNumber = _presenter.ParticleNumber;
            }
            ImGui.SameLine();
            if (ImGui.Button("+250##AddParticles"))
            {
                _presenter.AddParticles(250);
                _particleNumber = _presenter.ParticleNumber;
            }
            ImGui.SameLine();
            if (ImGui.Button("-250##AddParticles"))
            {
                _presenter.RemoveParticles(250);
                _particleNumber = _presenter.ParticleNumber;
            }

            // Number of types
            ImGui.Text("Number of Types");
            ImGui.InputInt("##TypeNumber", ref _typeNumber, 0, ImGuiInputTextFlags.ReadOnly);
            ImGui.SameLine();
            ImGui.BeginDisabled(_typeNumber >= _presenter.MaxParticleTypeNumber);
            if (ImGui.Button("+1##AddType", buttonSize))
            {
                _presenter.AddParticleType();
                _typeNumber = _presenter.ParticleTypeNumber;
            }
            ImGui.EndDisabled();
            ImGui.SameLine();
            ImGui.BeginDisabled(_typeNumber <= 1);
            if (ImGui.Button("-1##RemoveType", buttonSize))
            {
                _presenter.RemoveParticleType();
                _typeNumber = _presenter.ParticleTypeNumber;
            }
            ImGui.EndDisabled();

            // Type color editor
            _typeColorComponent.Render();
        }

        if (ImGui.CollapsingHeader("header2"))
        {
            _attractionFactorComponent.Render();
        }

        ImGui.End();
    }
}
