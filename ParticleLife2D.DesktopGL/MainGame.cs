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

    private float _particleDrawRadius = 2.5f;

    public MainGame() : base("Particle Life", 1600, 900)
    {
        _space = new Space(1600, 900, 6, 3000);
        _typeCollection = _space.ParticleTypeCollection;
        _particles = _space.Particles;
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        base.LoadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        // Main update logics
        _space.Update(gameTime.ElapsedGameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        // Main drawing logics
        DrawParticles();

        base.Draw(gameTime);
    }

    private void DrawParticles()
    {
        ShapeBatch.Begin();

        foreach (Particle p in _particles)
        {
            ShapeBatch.FillCircle(p.Position, _particleDrawRadius, _typeCollection.GetColor(p.TypeId));
        }

        ShapeBatch.End();
    }
}
