using Hexa.NET.ImGui;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
    // Simulation objects
    private Space _space;
    private IReadOnlyParticleTypeCollection _particleTypes;
    private IReadOnlyList<Particle> _particles;
    private float _simulationTimeStepCounter;

    // Initial parameters
    private readonly int _randomParticleTypeNumber = 7;
    private readonly int _particleNumber = 8000;
    private readonly float _particleDrawRadius = 2.5f;
    private readonly float _fixedSimulationTimeStep = 1.0f / 60;

    private SpriteFont _defaultFont;
    private FpsOverlay _fpsOverlay;
    private Camera2D _camera;
    private GuiRenderer _guiRenderer;

    // Gui components
    private ControlPanel _controlPanel;
    private ControlPanelPresenter _controlPanelPresenter;

    public MainGame() : base("Particle Life", 1600, 900)
    {
        _space = new Space(1920, 1920, _randomParticleTypeNumber, _particleNumber);
        _particleTypes = _space.ParticleTypes;
        _particles = _space.Particles;

        _controlPanelPresenter = new ControlPanelPresenter(_space);
        _controlPanel = new ControlPanel(_controlPanelPresenter);
    }

    protected override void Initialize()
    {
        base.Initialize();

        /* Main initialization logics */
        // 這裡才拿的到 GraphicsDevice 物件
        _camera = new Camera2D(GraphicsDevice)
        {
            Position = new Vector2(_space.Width / 2, _space.Height / 2),
            MinZoom = 0.1f,
            MaxZoom = 2.0f
        };
        _camera.Zoom = 0.4f;
        _guiRenderer = new GuiRenderer(this, GraphicsDevice, Input);
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        _defaultFont = Content.Load<SpriteFont>("Fonts/DefaultFont");

        _fpsOverlay = new FpsOverlay(new FpsCounter(1.0), _defaultFont, Vector2.Zero, Color.White);
        float overlayWidth = _fpsOverlay.GetMeasuringSize().X;
        _fpsOverlay.Position = new Vector2(Graphics.PreferredBackBufferWidth - overlayWidth - 5, 5);
    }

    protected override void UnloadContent()
    {
        _guiRenderer?.Dispose();

        Content.Unload();

        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        /* Main update logics */
        ImGuiIOPtr io = ImGui.GetIO();
        if (!io.WantCaptureMouse)
        {
            // Handle mouse events of monogame
            UpdateCamera();
        }
        else
        {
            // Handle mouse events of gui
        }

        // Update fps
        _fpsOverlay.Update(gameTime);

        // Check simulation time step
        _simulationTimeStepCounter += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_simulationTimeStepCounter >= _fixedSimulationTimeStep)
        {
            // Update simulation with fixed time step
            _simulationTimeStepCounter -= _fixedSimulationTimeStep;
            _space.Update(_fixedSimulationTimeStep);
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
            ShapeBatch.FillCircle(p.Position, _particleDrawRadius, _particleTypes[p.TypeId]);
        }
        ShapeBatch.End();

        // Draw fps overlay
        SpriteBatch.Begin();
        _fpsOverlay.Draw(SpriteBatch);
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
