using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.DesktopGL.MonoGameCore;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL;

public class MainGame : GameCore
{
    private Space _space;
    private ParticleTypeCollection _typeCollection;
    private List<Particle> _particles;

    private FpsHud _fpsHud;
    private SpriteFont _fpsFont;

    private float _particleDrawRadius = 2.5f;

    public MainGame() : base("Particle Life", 1600, 900)
    {
        _space = new Space(1600, 900, 6, 3000);
        _typeCollection = _space.ParticleTypeCollection;
        _particles = _space.Particles;

        _fpsHud = new FpsHud();
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        _fpsFont = Content.Load<SpriteFont>("Fonts/FpsFont");
    }

    protected override void UnloadContent()
    {
        Content.Unload();

        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        /* Main update logics */
        _fpsHud.Update(gameTime);
        _space.Update(gameTime.ElapsedGameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        /* Main drawing logics */
        // Draw particles
        ShapeBatch.Begin();
        DrawParticles();
        ShapeBatch.End();

        // Draw FPS hud
        SpriteBatch.Begin();
        _fpsHud.Draw(SpriteBatch, _fpsFont, new Vector2(0, 0), Color.White);
        SpriteBatch.End();

        base.Draw(gameTime);
    }

    private void DrawParticles()
    {
        foreach (Particle p in _particles)
        {
            ShapeBatch.FillCircle(p.Position, _particleDrawRadius, _typeCollection.GetColor(p.TypeId));
        }
    }
}
