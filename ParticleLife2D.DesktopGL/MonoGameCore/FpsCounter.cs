using Microsoft.Xna.Framework;

namespace ParticleLife2D.DesktopGL.MonoGameCore;

public class FpsCounter
{
    private double _updateInterval;
    private double _elapsedTime;
    private double _sampleTime;
    private double _fps;
    private int _frameCount;
    private int _updateCount;

    public double Fps => _fps;
    public int UpdateCount => _updateCount;

    public FpsCounter(double updateInterval)
    {
        _updateInterval = updateInterval;
        _elapsedTime = 0;
        _sampleTime = 0;
        _fps = 0;
        _frameCount = 0;
        _updateCount = 0;
    }

    public void Update(GameTime gameTime)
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
            _updateCount++;
        }
    }

    public void SetUpdateInterval(double value)
    {
        _updateInterval = value;
    }
}
