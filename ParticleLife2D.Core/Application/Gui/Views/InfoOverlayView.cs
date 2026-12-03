using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using Icon = ParticleLife2D.Core.Application.Gui.MaterialSymbolsSharpFont;
using NumVector2 = System.Numerics.Vector2;
using XnaVector2 = Microsoft.Xna.Framework.Vector2;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class InfoOverlayView : IGuiView
{
    private readonly InfoOverlayPresenter _presenter;

    private bool _isOverlayOpen;
    private bool _isOverlayMovable;
    private bool _resetOverlayPosition;

    private bool _showFpsDetails;
    private bool _showMouseDetails;
    private bool _showUniformGridDetails;

    public string OverlayWindowId { get; set; } = "InfoOverlay";
    public bool ShowOverlay
    {
        get => _isOverlayOpen;
        set => _isOverlayOpen = value;
    }

    public InfoOverlayView(InfoOverlayPresenter presenter)
    {
        _presenter = presenter;

        _isOverlayOpen = true;
        _isOverlayMovable = false;
        _resetOverlayPosition = false;

        _showFpsDetails = false;
        _showMouseDetails = false;
        _showUniformGridDetails = false;
    }

    public bool Render()
    {
        /*
         * Render settings in parent window.
         */

        ImGui.Checkbox("Show Overlay", ref _isOverlayOpen);

        ImGui.BeginDisabled(!_isOverlayOpen);
        ImGui.Checkbox("Movable", ref _isOverlayMovable);
        if (ImGui.Button($"{(char)Icon.Refresh} Reset Overlay Position"))
        {
            _resetOverlayPosition = true;
        }
        ImGui.EndDisabled();
        ImGui.Spacing();

        ImGui.Separator();
        ImGui.Spacing();

        ImGui.BeginDisabled(!_isOverlayOpen);
        ImGui.Checkbox("Show FPS Details", ref _showFpsDetails);
        ImGui.Checkbox("Show Mouse Details", ref _showMouseDetails);
        ImGui.Checkbox("Show Uniform Grid Details", ref _showUniformGridDetails);
        ImGui.EndDisabled();

        return false;
    }

    public void RenderOverlayWindow()
    {
        /*
         * Renders overlay window.
         */

        if (!_isOverlayOpen)
        {
            return;
        }

        ImGuiWindowFlags flags = ImGuiWindowFlags.AlwaysAutoResize
            | ImGuiWindowFlags.NoFocusOnAppearing
            | ImGuiWindowFlags.NoSavedSettings
            | ImGuiWindowFlags.NoDecoration
            | ImGuiWindowFlags.NoNav;

        if (!_isOverlayMovable)
        {
            flags |= ImGuiWindowFlags.NoMove;
        }

        ImGui.SetNextWindowPos(NumVector2.Zero, ImGuiCond.Once);
        ImGui.SetNextWindowBgAlpha(0.3f);
        if (ImGui.Begin(OverlayWindowId, flags))
        {
            // Context menu
            if (ImGui.BeginPopupContextWindow())
            {
                if (ImGui.MenuItem("Movable", _isOverlayMovable))
                {
                    _isOverlayMovable = !_isOverlayMovable;
                }

                if (ImGui.MenuItem("Reset Position"))
                {
                    _resetOverlayPosition = true;
                }

                ImGui.Separator();

                if (ImGui.MenuItem("Show FPS Details", _showFpsDetails))
                {
                    _showFpsDetails = !_showFpsDetails;
                }

                if (ImGui.MenuItem("Show Mouse Details", _showMouseDetails))
                {
                    _showMouseDetails = !_showMouseDetails;
                }

                if (ImGui.MenuItem("Show Uniform Grid Details", _showUniformGridDetails))
                {
                    _showUniformGridDetails = !_showUniformGridDetails;
                }

                ImGui.Separator();

                if (ImGui.MenuItem("Hide"))
                {
                    _isOverlayOpen = false;
                }

                ImGui.EndPopup();
            }

            if (_resetOverlayPosition)
            {
                ImGui.SetWindowPos(NumVector2.Zero);
                _resetOverlayPosition = false;
            }

            // Use table to make layout
            if (ImGui.BeginTable("InfoTable", 2))
            {
                RenderInfoTableRow("FPS:", _presenter.Fps.ToString("F0"));

                if (_showFpsDetails)
                {
                    RenderInfoTableRow("Frame Count:", _presenter.LastFrameCount.ToString());
                    RenderInfoTableRow("Elapsed Time:", $"{_presenter.LastElapsedTime:F3}(s)");
                }

                if (_showMouseDetails)
                {
                    RenderInfoTableEmptyRow();

                    NumVector2 screenPos = ImGui.GetMousePos();
                    XnaVector2 worldPos = _presenter.MouseWorldPosition;
                    RenderInfoTableRow("Mouse Screen Pos:", $"({screenPos.X:F0}, {screenPos.Y:F0})");
                    RenderInfoTableRow("Mouse World Pos:", $"({worldPos.X:F0}, {worldPos.Y:F0})");
                }

                if (_showUniformGridDetails)
                {
                    RenderInfoTableEmptyRow();

                    RenderInfoTableRow("Max Particle Density:", $"{_presenter.MaxCellParticleCount} / cell");
                    RenderInfoTableRow("UG Batch Count", _presenter.UGParallelBatchCount.ToString());
                }

                ImGui.EndTable();
            }

            ImGui.End();
        }
    }

    private void RenderInfoTableRow(string text0, string text1)
    {
        ImGui.TableNextRow();
        ImGui.TableSetColumnIndex(0);
        ImGui.TextUnformatted(text0);
        ImGui.TableSetColumnIndex(1);
        ImGui.TextUnformatted(text1);
    }

    private void RenderInfoTableEmptyRow()
    {
        ImGui.TableNextRow();
        ImGui.TableSetColumnIndex(0);
        ImGui.Dummy(new NumVector2(0, ImGui.GetStyle().CellPadding.Y));
    }
}
