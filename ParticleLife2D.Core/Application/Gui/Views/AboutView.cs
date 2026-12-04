using Hexa.NET.ImGui;
using ParticleLife2D.Core.Extensions;
using NumVector2 = System.Numerics.Vector2;

namespace ParticleLife2D.Core.Application.Gui.Views;

public class AboutView : IGuiView
{
    private readonly struct ThirdPartyInfo(string name, string license, string copyright)
    {
        public string Name { get; } = name;
        public string License { get; } = license;
        public string Copyright { get; } = copyright;
    }

    private readonly ThirdPartyInfo[] _thirdPartyCLInfos = [
        new ThirdPartyInfo(
            "ImGui Renderer Code",
            "MIT",
            "Copyright (C) 2022 Juna Meinhold"),
        new ThirdPartyInfo(
            "Noto Sans Font",
            "OFL-1.1",
            "Copyright 2022 The Noto Project Authors (https://github.com/notofonts/latin-greek-cyrillic)"),
        new ThirdPartyInfo(
            "Noto Sans CJK (HK, SC, TC, JP, KR) Fonts",
            "OFL-1.1",
            "Copyright 2014-2021 Adobe (http://www.adobe.com/), with Reserved Font Name 'Source'"),
        new ThirdPartyInfo(
            "Material Symbols Font (Subset)",
            "Apache-2.0",
            "Copyright 2026 Google LLC. All Rights Reserved.")
    ];

    private bool _isOpen;

    /// <summary>
    /// Control the open status of AboutView.
    /// </summary>
    public bool IsOpen
    {
        get => _isOpen;
        set => _isOpen = value;
    }

    public AboutView()
    {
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
            ImGui.Text("Particle Life 2D (MonoGame)");
            ImGui.TextLinkOpenURL(
                "Github",
                "https://github.com/dony-hsieh/particle-life-2d-monogame");
            ImGui.Spacing();

            ImGui.Separator();
            ImGui.Spacing();

            ImGui.Text("Version: dev");
            ImGui.Spacing();

            ImGui.Text("Copyright (C) 2026 Dony Hsieh.");
            ImGui.Text("Licensed under the Apache License, Version 2.0 .");
            ImGui.Spacing();

            ImGui.PushStyleVarX(ImGuiStyleVar.SeparatorTextAlign, 0.5f);
            ImGui.SeparatorText("Third-Party Notices");
            ImGui.PopStyleVar();

            // Third-party notices
            ThirdPartyInfo info;
            for (int i = 0; i < _thirdPartyCLInfos.Length; i++)
            {
                info = _thirdPartyCLInfos[i];
                ImGui.Spacing();
                ImGui.BulletTextWrapped("•", info.Name);
                ImGui.BulletTextWrapped("  ◦", info.Copyright);
                ImGui.BulletTextWrapped("  ◦", $"License under the {info.License} license.");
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
