using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;

namespace ParticleLife2D.DesktopGL.Gui.Presenters;

public class RuleTablePresenter
{
    private readonly ParticleTypeCollection _particleTypeCollectionRef;
    private readonly RuleTable<float> _ruleTableRef;

    public int FieldCount => _ruleTableRef.FieldCount;
    public float RuleValueUpperBound => _ruleTableRef.UpperBound;
    public float RuleValueLowerBound => _ruleTableRef.LowerBound;

    public RuleTablePresenter(ParticleTypeCollection particleTypeCollection, RuleTable<float> ruleTable)
    {
        _particleTypeCollectionRef = particleTypeCollection;
        _ruleTableRef = ruleTable;
    }

    public Color GetParticleTypeColor(int particleTypeId)
    {
        return _particleTypeCollectionRef.GetColor(particleTypeId);
    }

    public float GetRuleValue(int row, int col)
    {
        return _ruleTableRef[row, col];
    }

    public void SetRuleValue(int row, int col, float value)
    {
        _ruleTableRef[row, col] = value;
    }

    public float GetNormalizedRuleValue(int row, int col)
    {
        return _ruleTableRef.GetNormalizedValue(row, col);
    }
}
