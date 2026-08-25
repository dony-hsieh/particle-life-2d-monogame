using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Text;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class FpsOverlay
{
    private readonly FpsCounter _fpsCounter;
    private readonly StringBuilder _renderingText;

    public FpsCounter FpsCounter => _fpsCounter;
    public Color Color { get; set; } = Color.Black;
    public Vector2 Position { get; set; } = Vector2.Zero;

    public FpsOverlay(double updateInterval = 1)
    {
        _fpsCounter = new FpsCounter(updateInterval);
        _renderingText = new StringBuilder($"FPS : 999");
    }

    public void Update(GameTime gameTime)
    {
        if (_fpsCounter.Update(gameTime))
        {
            _renderingText.Clear();
            _renderingText.Append($"FPS : {Math.Min((int)_fpsCounter.Fps, 999)}");
        }
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font)
    {
        spriteBatch.DrawString(font, _renderingText, Position, Color);
    }

    public Vector2 GetMeasuringSize(SpriteFont font)
    {
        if (font != null)
        {
            return font.MeasureString(_renderingText);
        }

        return Vector2.Zero;
    }
}
