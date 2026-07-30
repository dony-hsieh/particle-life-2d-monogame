using Hexa.NET.ImGui;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Gui.Presenters;
using ParticleLife2D.DesktopGL.MonoGameCore.Gui;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using System;
using System.Numerics;

namespace ParticleLife2D.DesktopGL.Gui.Components;

public class RuleTableComponent : IGuiComponent
{
    private Vector2 _size;

    private readonly RuleTablePresenter _presenter;
    private readonly ParticleTypeCollection _particleTypeCollectionRef;
    private readonly RuleTable<float> _ruleTableRef;
    private float _upperBound;
    private float _lowerBound;
    private ColorScaleMapping _colorScaleMapping;

    public RuleTableComponent(RuleTablePresenter presenter, float width, float height, ColorScaleMapping colorScaleMapping)
    {
        _presenter = presenter;
        _size = new Vector2(width, height);
        _colorScaleMapping = colorScaleMapping;
        _particleTypeCollectionRef = _presenter.ParticleTypeCollection;
        _ruleTableRef = _presenter.AttractionFactors;
        _upperBound = _ruleTableRef.UpperBound;
        _lowerBound = _ruleTableRef.LowerBound;
    }

    public void Render()
    {
        ImDrawListPtr drawList = ImGui.GetWindowDrawList();
        Vector2 layoutCursor = ImGui.GetCursorScreenPos();
        int fieldCount = _ruleTableRef.FieldCount;
        float rectSize = Math.Min(_size.X, _size.Y) / (fieldCount + 1);
        float colorCircleRadius = rectSize / 2 * 0.9f;
        bool isValueRectHovered = false;

        int r, c, hovRow, hovCol;
        float rectX, rectY, ruleValue;
        uint color;
        Vector2 topLeft, bottomRight;

        // Row particle type colors
        for (r = 0; r < fieldCount; r++)
        {
            rectX = layoutCursor.X;
            rectY = layoutCursor.Y + (r + 1) * rectSize;
            color = _particleTypeCollectionRef.GetColor(r).ToAbgrUint();

            drawList.AddCircleFilled(
                new Vector2(rectX + rectSize / 2, rectY + rectSize / 2),
                colorCircleRadius,
                color);

            // Display the tip of particle type id
            topLeft = new Vector2(rectX, rectY);
            bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);
            if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
            {
                ImGui.SetTooltip($"P{r}");
            }
        }

        // Column particle type colors
        for (c = 0; c < fieldCount; c++)
        {
            rectX = layoutCursor.X + (c + 1) * rectSize;
            rectY = layoutCursor.Y;
            color = _particleTypeCollectionRef.GetColor(c).ToAbgrUint();

            drawList.AddCircleFilled(
                new Vector2(rectX + rectSize / 2, rectY + rectSize / 2),
                colorCircleRadius,
                color);

            // Display the tip of particle type id
            topLeft = new Vector2(rectX, rectY);
            bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);
            if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
            {
                ImGui.SetTooltip($"P{c}");
            }
        }

        // Value rects of RuleTable
        for (r = 0; r < fieldCount; r++)
        {
            for (c = 0; c < fieldCount; c++)
            {
                rectX = layoutCursor.X + (c + 1) * rectSize;
                rectY = layoutCursor.Y + (r + 1) * rectSize;
                ruleValue = _ruleTableRef[r, c];
                color = MatchColorScale(ruleValue);
                topLeft = new Vector2(rectX, rectY);
                bottomRight = new Vector2(rectX + rectSize, rectY + rectSize);

                drawList.AddRectFilled(topLeft, bottomRight, color);

                // Check hovering of value rect
                if (ImGui.IsMouseHoveringRect(topLeft, bottomRight))
                {
                    // Add highlight rect and the tip of value
                    drawList.AddRect(topLeft, bottomRight, 0xFFFFFFFF);
                    ImGui.SetTooltip($"{ruleValue:F3}");

                    isValueRectHovered = true;
                    hovRow = r;
                    hovCol = c;
                }
            }
        }

        // Clicking logic of value rect
        if (isValueRectHovered && ImGui.IsMouseClicked(ImGuiMouseButton.Left))
        {
            // TODO
        }

        // Move layout cursor by the size of component manually
        ImGui.Dummy(_size);
    }

    private uint MatchColorScale(float ruleValue)
    {
        float norm = (ruleValue - _lowerBound) / (_upperBound - _lowerBound);

        return _colorScaleMapping.GetColorAbgr(norm);
    }
}
