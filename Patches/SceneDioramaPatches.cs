#nullable enable
using System;
using FTK_MultiMax_Rework_v2.PatchHelpers;
using UnityEngine;
using static FTK_MultiMax_Rework_v2.Main;
using static FTK_MultiMax_Rework_v2.PatchHelpers.PatchPositions;

namespace FTK_MultiMax_Rework_v2.Patches;

[PatchType(typeof(SceneDiorama))]
public class SceneDioramaPatches
{
    [PatchMethod("Awake")]
    [PatchPosition(Postfix)]
    public static void FixDummyPositions(SceneDiorama __instance)
    {
        if (__instance == null) return;

        try
        {
            foreach (var diorama in __instance.GetComponentsInChildren<Diorama>())
            {
                if (diorama)
                    FixDiorama(diorama);
            }
        }
        catch (Exception e)
        {
            Log($"[MultiMax] ERROR in FixDummyPositions: {e.Message}");
        }
    }

    private static void FixDiorama(Diorama diorama)
    {
        Log($"Fixing dummy positions for {diorama.name}");
        if (diorama.m_LayoutTable == null)
        {
            Log($"WARNING: m_LayoutTable is null on diorama '{diorama.name}'");
            return;
        }

        foreach (var layout in diorama.m_LayoutTable.Values)
        {
            if (layout == null) continue;
            Transform? root = layout.m_TargetRoot;
            if (root == null)
            {
                Log($"WARNING: m_TargetRoot is null in layout for diorama '{diorama.name}'");
                continue;
            }
            TargetPositions.Fix(root);
        }
    } 
}