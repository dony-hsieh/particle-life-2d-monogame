using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLife2D.DesktopGL.MonoGameCore;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;

namespace ParticleLife2D.DesktopGL;

public class MainGame : GameCore
{
    public Space Space { get; private set; }

    public MainGame() : base("Particle Life", 1280, 720)
    {
        Space = new Space(1280, 720, 5, 1200);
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
        Space.Update(gameTime.ElapsedGameTime);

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

        ParticleTypeCollection typeCollection = Space.ParticleTypeCollection;
        foreach (Particle p in Space.Particles)
        {
            ShapeBatch.FillCircle(p.Position, 1.0f, typeCollection.GetColor(p.TypeId));
        }

        ShapeBatch.End();
    }
}
