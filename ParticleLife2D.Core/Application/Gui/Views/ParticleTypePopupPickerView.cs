using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Extensions;
using System;
using NumVector2 = System.Numerics.Vector2;
using NumVector4 = System.Numerics.Vector4;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class ParticleTypePopupPickerView : IGuiView
{
    private static readonly float TableGridGapSize = 5.0f;
    private static readonly float HoveredHighlightBorderThickness = 2.0f;
    private static readonly float SelectedHighlightBorderThickness = 3.0f;
    private static readonly float TriggerButtonPadding = 6.0f;

    private readonly ParticleTypePopupPickerPresenter _presenter;

    private int _selectedParticleType;
    private int _selectedRow;
    private int _selectedCol;
    private bool _selectedTypeChanged;

    public string PopupWindowId { get; set; }
    public string TriggerButtonLabel { get; set; }
    public bool AllowRandomType { get; set; }
    public int SelectedParticleType => _selectedParticleType;

    public ParticleTypePopupPickerView(ParticleTypePopupPickerPresenter presenter,
                                       string popupWindowId,
                                       string triggerButtonLabel,
                                       bool allowRandomType = true)
    {
        _presenter = presenter;

        PopupWindowId = popupWindowId;
        TriggerButtonLabel = triggerButtonLabel;
        AllowRandomType = allowRandomType;
        _selectedParticleType = allowRandomType ? -1 : 0;
        _selectedRow = -1;
        _selectedCol = -1;
    }

    public void SetSelectedParticleType(int particleTypeId)
    {
        _selectedParticleType = Math.Clamp(particleTypeId, -1, _presenter.ParticleTypeNumber - 1);
        _selectedRow = _selectedParticleType / 4;
        _selectedCol = _selectedParticleType % 4;
    }

    /// <inheritdoc path="//summary | //remarks"/>
    /// <returns>
    /// True if selected particle type is changed in this rendering. Otherwise false.
    /// </returns>
    public bool Render()
    {
        ImGuiStylePtr style = ImGui.GetStyle();
        ImDrawListPtr drawList = ImGui.GetWindowDrawList();
        NumVector2 layoutCursor = ImGui.GetCursorScreenPos();
        float frameHeight = ImGui.GetFrameHeight();
        float itemSpacing = style.ItemSpacing.X;

        // Trigger button params
        string displayText = (_selectedParticleType != -1) ? $"Type_{_selectedParticleType + 1}" : "Random";
        NumVector2 displayTextSize = ImGui.CalcTextSize(displayText);
        NumVector2 triggerBtnSize = new(
            2 * TriggerButtonPadding + frameHeight + itemSpacing + displayTextSize.X,
            frameHeight + 2 * TriggerButtonPadding);
        NumVector4 triggerBtnBgColor = style.Colors[(int)ImGuiCol.Button];

        // Trigger button
        if (ImGui.InvisibleButton($"##TriggerBtn_{PopupWindowId}", triggerBtnSize))
        {
            ImGui.OpenPopup(PopupWindowId);
        }
        ImGui.SetMouseCursorWhenItemHovered(ImGuiMouseCursor.Hand);

        // Draw background color of trigger button
        if (ImGui.IsItemActive())
        {
            triggerBtnBgColor = style.Colors[(int)ImGuiCol.ButtonActive];
        }
        else if (ImGui.IsItemHovered())
        {
            triggerBtnBgColor = style.Colors[(int)ImGuiCol.ButtonHovered];
        }
        drawList.AddRectFilled(
            layoutCursor,
            layoutCursor + triggerBtnSize,
            ImGui.ColorConvertFloat4ToU32(triggerBtnBgColor),
            style.FrameRounding);

        // Draw color rect inside the trigger button
        NumVector2 colorRectTopLeft = new(
            layoutCursor.X + TriggerButtonPadding,
            layoutCursor.Y + 0.5f * (triggerBtnSize.Y - frameHeight));
        NumVector2 colorRectBottomRight = new(
            colorRectTopLeft.X + frameHeight,
            colorRectTopLeft.Y + frameHeight);
        if (_selectedParticleType != -1)
        {
            drawList.AddRectFilled(
                colorRectTopLeft,
                colorRectBottomRight,
                _presenter.GetParticleTypeColorUint(_selectedParticleType),
                style.FrameRounding);
        }
        else
        {
            drawList.AddRectFilledMultiColor(
                colorRectTopLeft,
                colorRectBottomRight,
                0xFF0000FF,
                0xFF00FF00,
                0xFFFF0000,
                0xFFFF00FF);
        }

        // Draw display text
        NumVector2 displayTextPos = new(
            colorRectBottomRight.X + itemSpacing,
            layoutCursor.Y + 0.5f * (triggerBtnSize.Y - displayTextSize.Y));
        drawList.AddText(
            displayTextPos,
            ImGui.ColorConvertFloat4ToU32(style.Colors[(int)ImGuiCol.Text]),
            displayText);

        // Draw label text
        drawList.AddText(
            new NumVector2(layoutCursor.X + triggerBtnSize.X + itemSpacing, displayTextPos.Y),
            ImGui.ColorConvertFloat4ToU32(style.Colors[(int)ImGuiCol.Text]),
            TriggerButtonLabel);

        // Draw popup window
        ImGui.SetNextWindowSize(new NumVector2(10 * frameHeight, 14 * frameHeight), ImGuiCond.Appearing);
        ImGui.SetNextWindowPos(new NumVector2(layoutCursor.X, layoutCursor.Y + triggerBtnSize.Y), ImGuiCond.Appearing);
        if (ImGui.BeginPopup(PopupWindowId))
        {
            _selectedTypeChanged = RenderPopupWindow();
            ImGui.EndPopup();
        }

        return _selectedTypeChanged;
    }

    private bool RenderPopupWindow()
    {
        ImGuiStylePtr style = ImGui.GetStyle();

        bool selectedTypeChanged = false;

        // Title
        ImGui.Text(TriggerButtonLabel);
        ImGui.Spacing();

        ImDrawListPtr drawList = ImGui.GetWindowDrawList();
        NumVector2 layoutCursor = ImGui.GetCursorScreenPos();
        float frameHight = ImGui.GetFrameHeight();

        float rectSize = 2 * frameHight;
        float tableAreaSize = 4 * (rectSize + TableGridGapSize);
        float rectX, rectY;
        int particleTypeId;
        NumVector2 topLeft, bottomRight;

        // Draw 4x4 picker table
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                rectX = layoutCursor.X + col * (rectSize + TableGridGapSize);
                rectY = layoutCursor.Y + row * (rectSize + TableGridGapSize);
                topLeft = new NumVector2(rectX, rectY);
                bottomRight = new NumVector2(rectX + rectSize, rectY + rectSize);
                particleTypeId = row * 4 + col;

                drawList.AddRectFilled(
                    topLeft,
                    bottomRight,
                    (particleTypeId < _presenter.ParticleTypeNumber)
                        ? _presenter.GetParticleTypeColorUint(particleTypeId)
                        : 0xFF000000,
                    style.FrameRounding);

                if (particleTypeId < _presenter.ParticleTypeNumber && ImGui.IsMouseHoveringRect(topLeft, bottomRight))
                {
                    // Draw highlight rect
                    drawList.AddRect(
                        topLeft,
                        bottomRight,
                        0xFFFFFFFF,
                        style.FrameRounding,
                        HoveredHighlightBorderThickness);

                    ImGui.SetTooltip($"Type_{particleTypeId + 1}");
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);

                    if (ImGui.IsMouseClicked(ImGuiMouseButton.Left))
                    {
                        _selectedParticleType = particleTypeId;
                        _selectedRow = row;
                        _selectedCol = col;
                        selectedTypeChanged = true;
                    }
                }
            }
        }

        // Draw "random" option of picker table
        rectX = layoutCursor.X;
        rectY = layoutCursor.Y + 4 * (rectSize + TableGridGapSize);
        topLeft = new NumVector2(rectX, rectY);
        bottomRight = new NumVector2(rectX + 4 * rectSize + 3 * TableGridGapSize, rectY + rectSize);
        if (AllowRandomType)
        {
            drawList.AddRectFilledMultiColor(
                topLeft,
                bottomRight,
                0xFF0000FF,
                0xFF00FF00,
                0xFFFF0000,
                0xFFFF00FF);
        }
        else
        {
            drawList.AddRectFilled(topLeft, bottomRight, 0xFF000000);
        }

        if (AllowRandomType && ImGui.IsMouseHoveringRect(topLeft, bottomRight))
        {
            // Draw highlight rect
            drawList.AddRect(topLeft, bottomRight, 0xFFFFFFFF, 0.0f, HoveredHighlightBorderThickness);
            ImGui.SetTooltip("Random");
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);

            if (ImGui.IsMouseClicked(ImGuiMouseButton.Left))
            {
                _selectedParticleType = -1;
                selectedTypeChanged = true;
            }
        }

        // Highlight selected particle type
        float rectRounding = 0.0f;
        if (_selectedParticleType != -1)
        {
            rectX = layoutCursor.X + _selectedCol * (rectSize + TableGridGapSize);
            rectY = layoutCursor.Y + _selectedRow * (rectSize + TableGridGapSize);
            topLeft = new NumVector2(rectX, rectY);
            bottomRight = new NumVector2(rectX + rectSize, rectY + rectSize);
            rectRounding = style.FrameRounding;
        }
        drawList.AddRect(
            topLeft,
            bottomRight,
            0xFFFFFFFF,
            rectRounding,
            SelectedHighlightBorderThickness);

        ImGui.Dummy(new NumVector2(tableAreaSize, tableAreaSize + rectSize + TableGridGapSize));

        return selectedTypeChanged;
    }
}
