using Hexa.NET.ImGui;

namespace ParticleLife2D.Core.Extensions;

public static class ImGuiExtensions
{
    extension(ImGui)
    {
        public static void BulletTextWrapped(string bullet, string text)
        {
            ImGui.TextWrapped(bullet);
            ImGui.SameLine();
            ImGui.TextWrapped(text);
        }
    }
}
