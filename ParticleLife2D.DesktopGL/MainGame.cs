using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.DesktopGL.MonoGameCore;
using ParticleLife2D.DesktopGL.MonoGameCore.Input;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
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

    public MainGame() : base("Particle Life", 1600, 900)
    {
        _space = new Space(1920, 1080, _randomParticleTypeNumber, _particleNumber);
        _typeCollection = _space.ParticleTypeCollection;
        _particles = _space.Particles;
    }

    protected override void Initialize()
    {
        base.Initialize();

        /* Main initialization logics */
        _camera = new Camera2D(GraphicsDevice, zoomStep: 0.15f, minZoom: 0.3f, maxZoom: 3.3f)
        {
            Position = new Vector2(_space.Width / 2, _space.Height / 2),
            Zoom = 0.7f,
        };
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        _defaultFont = Content.Load<SpriteFont>("Fonts/DefaultFont");
        _fpsHud = new FpsHud(_defaultFont, new Vector2(10, 10), Color.White);
    }

    protected override void UnloadContent()
    {
        Content.Unload();

        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        /* Main update logics */
        UpdateCamera();

        _fpsHud.Update(gameTime);

        // Check simulation time step
        _simulationTimeStepCounter += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_simulationTimeStepCounter >= _fixedSimulationTimeStep)
        {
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

        // Draw FPS hud
        SpriteBatch.Begin();
        _fpsHud.Draw(SpriteBatch);
        SpriteBatch.End();

        base.Draw(gameTime);
    }

    public void UpdateCamera()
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
        // TODO : 這個拖曳移動的判斷邏輯需要更嚴謹。
        if (Input.Mouse.IsButtonPressing(MouseButton.Left))
        {
            // 讓 Camera 的位置往滑鼠移動方向的反方向移動
            _camera.MoveBy(-Input.Mouse.XDelta, -Input.Mouse.YDelta);
        }
    }
}
