using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Extensions;
using ParticleLife2D.Core.Simulation;
using ParticleLife2D.Core.Simulation.Collections;
using System;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public abstract class RuleTablePresenterBase
{
    private readonly Func<ISpaceState, IReadOnlyRuleTableFloat> _ruleTableSelector;

    protected ISpaceState Space { get; }
    protected ICommandSender SpaceCommandSender { get; }
    protected ColorMap ColorMap { get; }
    protected IReadOnlyRuleTableFloat RuleTable => _ruleTableSelector.Invoke(Space);

    public int ParticleTypeNumber => Space.ParticleTypes.Count;
    public int FieldCount => RuleTable.FieldCount;
    public float UpperBound => RuleTable.UpperBound;
    public float LowerBound => RuleTable.LowerBound;

    public bool CanValueBoundsBeModified { get; set; } = false;
    public float MinLowerBound { get; set; } = 0.0f;
    public float MaxUpperBound { get; set; } = 300.0f;

    protected RuleTablePresenterBase(ISpaceState space,
                                     ICommandSender spaceCommandSender,
                                     ColorMap colorMap,
                                     Func<ISpaceState, IReadOnlyRuleTableFloat> ruleTableSelector)
    {
        Space = space;
        SpaceCommandSender = spaceCommandSender;
        ColorMap = colorMap;
        _ruleTableSelector = ruleTableSelector;
    }

    public virtual void GetParticleTypeColors(ref uint[] container)
    {
        if (container.Length != Space.ParticleTypes.Count)
        {
            container = new uint[Space.ParticleTypes.Count];
        }

        for (int i = 0; i < container.Length; i++)
        {
            container[i] = Space.ParticleTypes[i].ToAbgrUint();
        }
    }

    public virtual uint GetMappedColor(int rowIndex, int colIndex)
    {
        return ColorMap.GetColorAbgr(RuleTable.GetNormalizedValue(rowIndex, colIndex));
    }

    public virtual float GetRuleValue(int rowIndex, int colIndex)
    {
        return RuleTable[rowIndex, colIndex];
    }

    public virtual void ChangeRuleValue(int rowIndex, int colIndex, float ruleValue)
    {
        SpaceCommandSender.Send(new ChangeRuleValueCommand(
            RuleTable: RuleTable,
            RowIndex: rowIndex,
            ColIndex: colIndex,
            RuleValue: ruleValue));
    }

    public virtual void ChangeAllRuleValue(float ruleValue)
    {
        SpaceCommandSender.Send(new ChangeAllRuleValueCommand(
            RuleTable: RuleTable,
            RuleValue: ruleValue));
    }

    public virtual void RandomizeRuleTable()
    {
        SpaceCommandSender.Send(new RandomizeRuleTableCommand(RuleTable));
    }

    public virtual void ChangeRuleValueBounds(float lowerBound, float upperBound)
    {
        SpaceCommandSender.Send(new ChangeRuleValueBoundsCommand(
            RuleTable: RuleTable,
            LowerBound: lowerBound,
            UpperBound: upperBound));
    }
}
