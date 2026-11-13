using Hexa.NET.ImGui;

namespace ParticleLife2D.Core.Extensions;

public static class ImGuiExtensions
{
    extension(ImGui)
    {
        public static void SetMouseCursorWhenItemHovered(ImGuiMouseCursor cursor)
        {
            if (ImGui.IsItemHovered())
            {
                ImGui.SetMouseCursor(cursor);
            }
        }

        public static void SetMouseCursorWhenItemHovered(ImGuiHoveredFlags hovFlags, ImGuiMouseCursor cursor)
        {
            if (ImGui.IsItemHovered(hovFlags))
            {
                ImGui.SetMouseCursor(cursor);
            }
        }
    }
}
