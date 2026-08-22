using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Command.Simulation;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System.Collections.Generic;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class ParticleSettingPresenter
{
    private readonly ICommandDispatcher _spaceCommand;
    private readonly IReadOnlyParticleTypeCollection _particleTypes;
    private readonly IReadOnlyList<Particle> _particles;

    public int MaxParticleTypeNumber => 16;

    public int ParticleTypeNumber => _particleTypes.Count;
    public int ParticleNumber => _particles.Count;

    public ParticleSettingPresenter(ISpaceState space)
    {
        _spaceCommand = space.CommandDispatcher;
        _particleTypes = space.ParticleTypes;
        _particles = space.Particles;
    }

    public void ChangeParticleNumber(int number)
    {
        int diff = number - _particles.Count;

        if (diff > 0)
        {
            _spaceCommand.Dispatch(new AddParticlesCommand(diff));
        }
        else if (diff < 0)
        {
            _spaceCommand.Dispatch(new RemoveParticlesCommand(-1 * diff));
        }
    }

    public void IncreaseParticleNumber(int number = 250)
    {
        _spaceCommand.Dispatch(new AddParticlesCommand(number));
    }

    public void DecreaseParticleNumber(int number = 25)
    {
        _spaceCommand.Dispatch(new RemoveParticlesCommand(number));
    }

    public void AddParticleType()
    {
        _spaceCommand.Dispatch(new AddParticleTypeCommand());
    }

    public void RemoveParticleType()
    {
        _spaceCommand.Dispatch(new RemoveParticleTypeCommand());
    }

    public void GetParticleTypeColors(ref NumVector4[] container)
    {
        if (container.Length != _particleTypes.Count)
        {
            container = new NumVector4[_particleTypes.Count];
        }

        for (int i = 0; i < container.Length; i++)
        {
            container[i] = _particleTypes[i].ToNormalizedRgbaVector();
        }
    }

    public void ChangeParticleTypeColor(int particleTypeId, in NumVector4 color)
    {
        _spaceCommand.Dispatch(new ChangeParticleTypeColorCommand(
            particleTypeId,
            Color.FromRgbaVector(in color)));
    }

    public void RandomizeParticleTypeColors()
    {
        _spaceCommand.Dispatch(new RandomizeParticleTypeColorCommand());
    }
}
