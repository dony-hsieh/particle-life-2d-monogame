using Hexa.NET.ImGui;
using ParticleLife2D.Core.Application.Gui.Presenters;
using ParticleLife2D.Core.Extensions;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class AboutView : IGuiView
{
    private readonly AboutPresenter _presenter;
    private readonly string _appVersionText;
    private readonly string _appLicenseText;

    private bool _isOpen;

    /// <summary>
    /// Control the open status of AboutView.
    /// </summary>
    public bool IsOpen
    {
        get => _isOpen;
        set => _isOpen = value;
    }

    public AboutView(AboutPresenter presenter)
    {
        _presenter = presenter;
        _appVersionText = $"Version: {_presenter.AppVersion}";
        _appLicenseText = $"Licensed under the {_presenter.AppLicense} license.";

        _isOpen = false;
    }

    public bool Render()
    {
        if (!_isOpen)
        {
            return false;
        }

        ImGuiWindowFlags flags = ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoCollapse;
        NumVector2 viewport = ImGui.GetMainViewport().WorkSize;
        NumVector2 windowSize = new(720, 480);
        
        ImGui.SetNextWindowSize(windowSize, ImGuiCond.Appearing);
        ImGui.SetNextWindowSizeConstraints(new NumVector2(300), new NumVector2(ImGui.GETFLTMAX()));
        ImGui.SetNextWindowPos(
            new NumVector2(0.5f * (viewport.X - windowSize.X), 0.5f * (viewport.Y - windowSize.Y)),
            ImGuiCond.Appearing);

        if (ImGui.Begin("About Particle Life 2D", ref _isOpen, flags))
        {
            ImGui.Text(_presenter.AppProductName);
            ImGui.TextLinkOpenURL("Github", _presenter.ProjectUrl);
            ImGui.Spacing();

            ImGui.Separator();
            ImGui.Spacing();

            ImGui.Text(_appVersionText);
            ImGui.Spacing();

            ImGui.Text(_presenter.AppCopyright);
            ImGui.Text(_appLicenseText);
            ImGui.Spacing();

            ImGui.PushStyleVarX(ImGuiStyleVar.SeparatorTextAlign, 0.5f);
            ImGui.SeparatorText("Third-Party Components");
            ImGui.PopStyleVar();

            ImGui.PushTextWrapPos(0);
            ImGui.TextDisabled(
                "This application uses following third-party components, "
                + "please refer to the THIRD-PARTY-NOTICES.md file for more details.");
            ImGui.PopTextWrapPos();

            // Third-party components
            var infos = _presenter.ThirdPartyComponentInfos;
            for (int i = 0; i < infos.Length; i++)
            {
                ImGui.Spacing();
                ImGui.BulletTextWrapped("•", infos[i].Name);
                ImGui.BulletTextWrapped("  ◦", infos[i].Copyright);
                ImGui.BulletTextWrapped("  ◦", infos[i].License);
                ImGui.Spacing();
                ImGui.Separator();
            }

            if (ImGui.IsKeyPressed(ImGuiKey.Escape) && ImGui.IsWindowFocused())
            {
                _isOpen = false;
            }

            ImGui.End();
        }

        return false;
    }
}
