using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Text;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class FpsOverlay
{
    private readonly FpsCounter _fpsCounter;
    private readonly StringBuilder _renderingText;

    private int _updateCount;

    public FpsCounter FpsCounter => _fpsCounter;
    public Color Color { get; set; } = Color.Black;
    public Vector2 Position { get; set; } = Vector2.Zero;
    public bool Visible { get; set; } = true;

    public FpsOverlay(double fpsCounterUpdateInterval = 1.0)
    {
        _fpsCounter = new FpsCounter(fpsCounterUpdateInterval);
        _renderingText = new StringBuilder($"FPS : 999");
    }

    public void Update(GameTime gameTime)
    {
        _fpsCounter.Update(gameTime);

        if (Visible && _updateCount != _fpsCounter.UpdateCount)
        {
            _updateCount = _fpsCounter.UpdateCount;
            _renderingText.Clear();
            _renderingText.Append($"FPS : {Math.Min(_fpsCounter.Fps, 999):F0}");
        }
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font)
    {
        if (Visible)
        {
            spriteBatch.DrawString(font, _renderingText, Position, Color);
        }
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
