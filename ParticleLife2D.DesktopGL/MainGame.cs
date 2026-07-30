using Hexa.NET.ImGui;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.DesktopGL.Gui;
using ParticleLife2D.DesktopGL.Gui.Components;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using ParticleLife2D.DesktopGL.MonoGameCore.Input;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL;

public class MainGame : GameCore
{
    // Simulation
    private Space _space;
    private ParticleTypeCollection _typeCollection;
    private List<Particle> _particles;
    private float _simulationTimeStepCounter;

    // Simulation parameters
    private int _randomParticleTypeNumber = 7;
    private int _particleNumber = 6000;
    private float _particleDrawRadius = 2.5f;
    private float _fixedSimulationTimeStep = 1.0f / 60;

    private FpsHud _fpsHud;
    private SpriteFont _defaultFont;
    private Camera2D _camera;
    private GuiRenderer _guiRenderer;

    // Gui components
    private ControlPanel _controlPanel;
    private ControlPanelPresenter _controlPanelPresenter;
    private RuleTableComponent _attractionFactorComponent;
    private RuleTablePresenter _attractionFactorPresenter;

    public MainGame() : base("Particle Life", 1600, 900)
    {
        _space = new Space(1920, 1080, _randomParticleTypeNumber, _particleNumber);
        _typeCollection = _space.ParticleTypeCollection;
        _particles = _space.Particles;

        ColorScaleMapping attractionFactorColorScale = new(
            [new Color(255, 0, 0), new Color(0, 0, 255)], 31);

        _attractionFactorPresenter = new RuleTablePresenter(_space);
        _attractionFactorComponent = new RuleTableComponent(_attractionFactorPresenter, 300, 300, attractionFactorColorScale);
        _controlPanelPresenter = new ControlPanelPresenter(_space);
        _controlPanel = new ControlPanel(_controlPanelPresenter, _attractionFactorComponent);
    }

    protected override void Initialize()
    {
        base.Initialize();

        /* Main initialization logics */
        // 這裡才拿的到 GraphicsDevice 物件
        _camera = new Camera2D(GraphicsDevice)
        {
            Position = new Vector2(_space.Width / 2, _space.Height / 2),
            Zoom = 0.7f,
        };
        _fpsHud = new FpsHud(_defaultFont, new Vector2(5, 5), Color.White);
        _guiRenderer = new GuiRenderer(this, GraphicsDevice, Input);
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        _defaultFont = Content.Load<SpriteFont>("Fonts/DefaultFont");
    }

    protected override void UnloadContent()
    {
        _fpsHud?.Dispose();
        _guiRenderer?.Dispose();

        Content.Unload();

        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        /* Main update logics */
        ImGuiIOPtr io = ImGui.GetIO();
        if (io.WantCaptureMouse)
        {
            // Handle mouse events of gui
        }
        else
        {
            // Handle mouse events of monogame
            UpdateCamera();
        }

        // Update fps
        _fpsHud.Update(gameTime);

        // Check simulation time step
        _simulationTimeStepCounter += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_simulationTimeStepCounter >= _fixedSimulationTimeStep)
        {
            // Update simulation with fixed time step
            _space.Update(_fixedSimulationTimeStep);
            _simulationTimeStepCounter -= _fixedSimulationTimeStep;
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        /* Main drawing logics */
        // Draw particles
        ShapeBatch.Begin(view: _camera.GetTransformMatrix());
        foreach (Particle p in _particles)
        {
            ShapeBatch.FillCircle(p.Position, _particleDrawRadius, _typeCollection.GetColor(p.TypeId));
        }
        ShapeBatch.End();

        // Draw fps hud
        SpriteBatch.Begin();
        _fpsHud.Draw(SpriteBatch);
        SpriteBatch.End();

        // Draw gui
        _guiRenderer.BeforeLayout(gameTime);
        _controlPanel.Render();
        _guiRenderer.AfterLayout();

        base.Draw(gameTime);
    }

    private void UpdateCamera()
    {
        // Zoom of camera
        if (Input.Mouse.ScrollWheelDelta > 0)
        {
            _camera.ZoomIn();
        }
        else if (Input.Mouse.ScrollWheelDelta < 0)
        {
            _camera.ZoomOut();
        }

        // Drag movement of camera
        if (Input.Mouse.IsButtonPressing(MouseButton.Left))
        {
            // 讓 Camera 的位置往滑鼠移動方向的反方向移動
            _camera.MoveBy(-Input.Mouse.XDelta, -Input.Mouse.YDelta);
        }
    }
}
