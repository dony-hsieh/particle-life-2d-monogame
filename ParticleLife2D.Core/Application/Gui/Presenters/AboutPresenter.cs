using System;
using System.Reflection;

namespace ParticleLife2D.Core.Application.Gui.Presenters;

public readonly struct ThirdPartyComponentInfo(string name, string license, string copyright)
{
    public string Name { get; } = name;
    public string License { get; } = license;
    public string Copyright { get; } = copyright;
}

public class AboutPresenter
{
    private readonly ThirdPartyComponentInfo[] _thirdPartyComponentInfos = [
        new ThirdPartyComponentInfo(
            "ImGui Renderer Code",
            "MIT License",
            "Copyright (C) 2022 Juna Meinhold"),
        new ThirdPartyComponentInfo(
            "Noto Sans Font",
            "OFL-1.1 License",
            "Copyright 2022 The Noto Project Authors (https://github.com/notofonts/latin-greek-cyrillic)"),
        new ThirdPartyComponentInfo(
            "Noto Sans CJK (HK, SC, TC, JP, KR) Fonts",
            "OFL-1.1 License",
            "Copyright 2014-2021 Adobe (http://www.adobe.com/), with Reserved Font Name 'Source'"),
        new ThirdPartyComponentInfo(
            "Material Symbols Font (Subset)",
            "Apache-2.0 License",
            "Copyright 2026 Google LLC. All Rights Reserved.")
    ];

    public string AppVersion { get; }
    public string AppProductName { get; }
    public string AppCopyright { get; }
    public string AppLicense { get; } = "Apache-2.0";
    public string ProjectUrl { get; } = "https://github.com/dony-hsieh/particle-life-2d-monogame";

    public ReadOnlySpan<ThirdPartyComponentInfo> ThirdPartyComponentInfos => _thirdPartyComponentInfos.AsSpan();

    public AboutPresenter()
    {
        var assembly = Assembly.GetEntryAssembly()!;
        AppVersion = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "?";
        AppProductName = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? "?";
        AppCopyright = assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? "?";
    }
}
