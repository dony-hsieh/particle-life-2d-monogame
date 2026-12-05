using Hexa.NET.ImGui;

namespace ParticleLife2D.Core.Application.Gui.ErrorViews;

public enum ErrorGroupOpenFlag
{
    None,
    ExtendAll,
    FoldAll
}

public class ErrorView
{
    /// <summary>Render a single error view as a CollapsingHeader.</summary>
    /// <param name="id">The ID of the CollapsingHeader.</param>
    /// <param name="info">A single ErrorViewInfo.</param>
    public static void RenderSingleError(string id, in ErrorViewInfo info)
    {
        if (ImGui.CollapsingHeader($"{info.Title}##{id}", ImGuiTreeNodeFlags.DefaultOpen))
        {
            ImGui.TextWrapped(info.Body);

            if (info.Details.Length > 0 && ImGui.TreeNodeEx($"Details##{id}"))
            {
                RenderErrorDetailTable(id, info.Details);
                ImGui.TreePop();
            }
        }
    }

    /// <summary>
    /// Render a group of error views in a CollapsingHeader.
    /// The items in the error group will be rendered as TreeNodes under the CollapsingHeader.
    /// </summary>
    /// <param name="header">The caption displayed on the CollapsingHeader.</param>
    /// <param name="infos">An ErrorViewInfo collection.</param>
    /// <param name="flag">The flag that can control the open states of the error group.</param>
    public static void RenderMultipleErrors(string header,
                                            ErrorViewInfo[] infos,
                                            ErrorGroupOpenFlag flag = ErrorGroupOpenFlag.None)
    {
        if (ImGui.CollapsingHeader(header, ImGuiTreeNodeFlags.DefaultOpen))
        {
            int idCounter = 1;
            foreach (ErrorViewInfo info in infos)
            {
                switch (flag)
                {
                    case ErrorGroupOpenFlag.ExtendAll:
                        ImGui.SetNextItemOpen(true);
                        break;
                    case ErrorGroupOpenFlag.FoldAll:
                        ImGui.SetNextItemOpen(false);
                        break;
                    default:
                        break;
                }

                ImGui.PushID(idCounter);
                if (ImGui.TreeNodeEx(info.Title))
                {
                    ImGui.TextWrapped(info.Body);
                    RenderErrorDetailTable("Details", info.Details);
                    ImGui.TreePop();
                }
                ImGui.PopID();

                idCounter++;
            }
        }
    }

    private static void RenderErrorDetailTable(string tableId, ErrorDetailItem[] details)
    {
        if (ImGui.BeginTable(tableId, 2, ImGuiTableFlags.Borders))
        {
            ImGui.TableSetupColumn("ValueColumn", ImGuiTableColumnFlags.WidthStretch, 3.0f);
            ImGui.TableSetupColumn("LabelColumn", ImGuiTableColumnFlags.WidthStretch, 1.0f);

            for (int row = 0; row < details.Length; row++)
            {
                ImGui.TableNextRow();

                ImGui.TableSetColumnIndex(0);
                ImGui.TextWrapped(details[row].Value);

                ImGui.TableSetColumnIndex(1);
                ImGui.TextWrapped(details[row].Label);
            }

            ImGui.EndTable();
        }
    }
}
