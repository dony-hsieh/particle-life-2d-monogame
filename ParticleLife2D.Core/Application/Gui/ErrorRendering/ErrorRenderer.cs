using Hexa.NET.ImGui;

namespace ParticleLife2D.Core.Application.Gui.ErrorRendering;

public enum TreeNodeOpenFlag
{
    None,
    ExtendAll,
    FoldAll
}

public class ErrorRenderer
{
    /// <summary>Render with a single error template.</summary>
    public void RenderSingle(string id, in ErrorRenderingInfo info)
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

    /// <summary>Render with an error collection template.</summary>
    public void RenderCollection(string header,
                                 ErrorRenderingInfo[] infos,
                                 TreeNodeOpenFlag treeNodeOpenFlag = TreeNodeOpenFlag.None)
    {
        if (ImGui.CollapsingHeader(header, ImGuiTreeNodeFlags.DefaultOpen))
        {
            int idCounter = 1;
            foreach (ErrorRenderingInfo info in infos)
            {
                switch (treeNodeOpenFlag)
                {
                    case TreeNodeOpenFlag.ExtendAll:
                        ImGui.SetNextItemOpen(true);
                        break;
                    case TreeNodeOpenFlag.FoldAll:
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

    private void RenderErrorDetailTable(string tableId, ErrorDetail[] details)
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
