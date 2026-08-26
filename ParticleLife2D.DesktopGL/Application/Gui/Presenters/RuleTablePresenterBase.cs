using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation;
using ParticleLife2D.DesktopGL.Simulation.Collections;

namespace ParticleLife2D.DesktopGL.Application.Gui.Presenters;

public abstract class RuleTablePresenterBase
{
    protected readonly IReadOnlyRuleTableFloat _ruleTable;
    protected readonly IReadOnlyParticleTypeCollection _particleTypes;
    protected readonly ICommandSender _spaceCommandSender;
    protected readonly ColorScaleMapping _colorScaleMapping;

    public int ParticleTypeNumber => _particleTypes.Count;
    public int FieldCount => _ruleTable.FieldCount;
    public float UpperBound => _ruleTable.UpperBound;
    public float LowerBound => _ruleTable.LowerBound;

    public bool CanValueBoundsBeModified { get; set; } = false;
    public float MinLowerBound { get; set; } = 0.0f;
    public float MaxUpperBound { get; set; } = 300.0f;

    protected RuleTablePresenterBase(IReadOnlyRuleTableFloat ruleTable,
                                     IReadOnlyParticleTypeCollection particleTypes,
                                     ICommandSender spaceCommandSender,
                                     ColorScaleMapping colorScaleMapping)
    {
        _ruleTable = ruleTable;
        _particleTypes = particleTypes;
        _spaceCommandSender = spaceCommandSender;
        _colorScaleMapping = colorScaleMapping;
    }

    public virtual void GetParticleTypeColors(ref uint[] container)
    {
        if (container.Length != _particleTypes.Count)
        {
            container = new uint[_particleTypes.Count];
        }

        for (int i = 0; i < container.Length; i++)
        {
            container[i] = _particleTypes[i].ToAbgrUint();
        }
    }

    public virtual uint GetNormalizedColorScale(int rowIndex, int colIndex)
    {
        return _colorScaleMapping.GetColorAbgr(_ruleTable.GetNormalizedValue(rowIndex, colIndex));
    }

    public virtual float GetRuleValue(int rowIndex, int colIndex)
    {
        return _ruleTable[rowIndex, colIndex];
    }

    public virtual void ChangeRuleValue(int rowIndex, int colIndex, float ruleValue)
    {
        _spaceCommandSender.Send(new ChangeRuleValueCommand(
            RuleTable: _ruleTable,
            RowIndex: rowIndex,
            ColIndex: colIndex,
            RuleValue: ruleValue));
    }

    public virtual void RandomizeRuleTable()
    {
        _spaceCommandSender.Send(new RandomizeRuleTableCommand(_ruleTable));
    }

    public virtual void ChangeRuleValueBounds(float lowerBound, float upperBound)
    {
        _spaceCommandSender.Send(new ChangeRuleValueBoundsCommand(
            RuleTable: _ruleTable,
            LowerBound: lowerBound,
            UpperBound: upperBound));
    }
}
