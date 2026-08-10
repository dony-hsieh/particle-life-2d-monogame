using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using System;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

class TypeColorPresenter
{
    private readonly IReadOnlyParticleTypeCollection _particleTypes;

    public int TypeCount => _particleTypes.Count;

    public TypeColorPresenter(IReadOnlyParticleTypeCollection particleTypes)
    {
        _particleTypes = particleTypes;
    }

    public void GetColorVectors(NumVector4[] container)
    {
        if (container.Length != _particleTypes.Count)
        {
            throw new ArgumentException("The length of container is not match the TypeCount.", nameof(container));
        }

        for (int i = 0; i < _particleTypes.Count; i++)
        {
            container[i] = _particleTypes.GetColor(i).ToRgbaVector();
        }
    }

    public void ChangeColor(int particleTypeId, in NumVector4 colorVector)
    {
        // TODO
    }
}
