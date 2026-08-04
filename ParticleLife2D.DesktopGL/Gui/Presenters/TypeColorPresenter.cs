using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using System;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

class TypeColorPresenter
{
    private readonly ParticleTypeCollection _particleTypeCollectionRef;

    public int TypeCount => _particleTypeCollectionRef.Count;

    public TypeColorPresenter(ParticleTypeCollection particleTypeCollection)
    {
        _particleTypeCollectionRef = particleTypeCollection;
    }

    public void GetColorVectors(NumVector4[] container)
    {
        if (container.Length != _particleTypeCollectionRef.Count)
        {
            throw new ArgumentException("The length of container is not match the TypeCount.", nameof(container));
        }

        for (int i = 0; i < _particleTypeCollectionRef.Count; i++)
        {
            container[i] = _particleTypeCollectionRef.GetColor(i).ToRgbaVector();
        }
    }

    public void ChangeColor(int particleTypeId, in NumVector4 colorVector)
    {
        _particleTypeCollectionRef.SetColor(particleTypeId, Color.FromRgbaVector(in colorVector));
    }
}
