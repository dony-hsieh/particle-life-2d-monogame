using Microsoft.Xna.Framework;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class FpsCounter
{
    private double _updateInterval;
    private double _elapsedTime;
    private double _sampleTime;
    private double _fps;
    private int _frameCount;

    public double Fps => _fps;

    public FpsCounter(double updateInterval)
    {
        _updateInterval = updateInterval;
        _elapsedTime = 0;
        _sampleTime = 0;
        _fps = 0;
        _frameCount = 0;
    }

    /// <summary>
    /// Update counter with gameTime.
    /// This method returns true when the Fps attribute is updated in current frame.
    /// </summary>
    public bool Update(GameTime gameTime)
    {
        double dt = gameTime.ElapsedGameTime.TotalSeconds;

        _elapsedTime += dt;
        _sampleTime += dt;
        _frameCount++;

        if (_elapsedTime >= _updateInterval)
        {
            _fps = _frameCount / _sampleTime;
            _elapsedTime -= _updateInterval;
            _sampleTime = 0;
            _frameCount = 0;

            return true;
        }

        return false;
    }

    public void SetUpdateInterval(double value)
    {
        _updateInterval = value;
    }
}
