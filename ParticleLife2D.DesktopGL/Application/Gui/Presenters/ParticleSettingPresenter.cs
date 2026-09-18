using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System.Collections.Generic;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.DesktopGL.Application.Gui.Presenters;

public class ParticleSettingPresenter
{
    private readonly IReadOnlyParticleTypeCollection _particleTypes;
    private readonly IReadOnlyList<Particle> _particles;
    private readonly ICommandSender _spaceCommandSender;
    private readonly ICommandSender _appCommandSender;

    public int MaxParticleTypeNumber => 16;

    public int ParticleTypeNumber => _particleTypes.Count;
    public int ParticleNumber => _particles.Count;

    public ParticleSettingPresenter(
        ISpaceState space,
        [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender,
        [FromKeyedServices(CommandHandlerServiceKey.App)] ICommandSender appCommandSender)
    {
        _particleTypes = space.ParticleTypes;
        _particles = space.Particles;
        _spaceCommandSender = spaceCommandSender;
        _appCommandSender = appCommandSender;
    }

    public void ChangeParticleNumber(int number)
    {
        int diff = number - _particles.Count;

        if (diff > 0)
        {
            _spaceCommandSender.Send(new AddParticlesCommand(diff));
        }
        else if (diff < 0)
        {
            _spaceCommandSender.Send(new RemoveParticlesCommand(-1 * diff));
        }
    }

    public void IncreaseParticleNumber(int number = 250)
    {
        _spaceCommandSender.Send(new AddParticlesCommand(number));
    }

    public void DecreaseParticleNumber(int number = 250)
    {
        _spaceCommandSender.Send(new RemoveParticlesCommand(number));
    }

    public void AddParticleType()
    {
        _spaceCommandSender.Send(new AddParticleTypeCommand());
    }

    public void RemoveParticleType()
    {
        _spaceCommandSender.Send(new RemoveParticleTypeCommand());
        _appCommandSender.Send(new ParticleTypeNumberChangedCommand());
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
        _spaceCommandSender.Send(new ChangeParticleTypeColorCommand(
            particleTypeId,
            Color.FromRgbaVector(in color)));
    }

    public void RandomizeParticleTypeColors()
    {
        _spaceCommandSender.Send(new RandomizeParticleTypeColorsCommand());
    }

    public void RandomizeParticles()
    {
        _spaceCommandSender.Send(new RandomizeParticlesCommand());
    }
}
