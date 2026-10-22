using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Extensions;
using ParticleLife2D.Core.Simulation;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public class ParticleSettingPresenter
{
    private readonly ISpaceState _space;
    private readonly ICommandSender _spaceCommandSender;
    private readonly ICommandSender _appCommandSender;

    public int MaxParticleTypeNumber => 16;
    public int ParticleTypeNumber => _space.ParticleTypes.Count;
    public int ParticleNumber => _space.Particles.Count;

    public ParticleSettingPresenter(
        ISpaceState space,
        [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandSender spaceCommandSender,
        [FromKeyedServices(CommandHandlerServiceKey.App)] ICommandSender appCommandSender)
    {
        _space = space;
        _spaceCommandSender = spaceCommandSender;
        _appCommandSender = appCommandSender;
    }

    public void ChangeParticleNumber(int number)
    {
        int diff = number - _space.Particles.Count;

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
        if (container.Length != _space.ParticleTypes.Count)
        {
            container = new NumVector4[_space.ParticleTypes.Count];
        }

        for (int i = 0; i < container.Length; i++)
        {
            container[i] = _space.ParticleTypes[i].ToNormalizedRgbaVector();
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
