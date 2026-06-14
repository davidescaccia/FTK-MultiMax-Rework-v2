using System;
using FTK_MultiMax_Rework_v2.PatchHelpers;
using static FTK_MultiMax_Rework_v2.PatchHelpers.PatchPositions;
using static FTK_MultiMax_Rework_v2.Main;
using UnityEngine;

namespace FTK_MultiMax_Rework_v2.Patches
{
    [PatchType(typeof(uiPlayerMainHud))]
    public class uiPlayerMainHudPatches
    {
        [PatchMethod("Update")]
        [PatchPosition(Prefix)]
        public static void PlaceUI(ref uiPlayerMainHud __instance) {
            try
            {
                if (__instance.m_Cow == null) return;

                int turnIndex = __instance.m_Cow.m_FTKPlayerID.TurnIndex;
                int gMaxPlayers = GameFlowMC.gMaxPlayers;
                if (gMaxPlayers <= 1) return;

                float delta = 725f;
                float distance = 2 * delta;
                
                RectTransform rectTransform = __instance.GetComponent<RectTransform>();
                if (rectTransform == null) return;

                float num4 = rectTransform.rect.width - 220f;
                float num5 = distance / gMaxPlayers;
                float num6 = (num4 > 0f) ? Mathf.Min(1f, num5 / num4) : 1f;
                
                float lerpT = turnIndex / (float)(gMaxPlayers - 1);
                rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-delta, delta, lerpT), rectTransform.anchoredPosition.y);
                rectTransform.localScale = new Vector3(num6, num6, num6);
            }
            catch (Exception e)
            {
                Log($"[MultiMax] ERROR in PlaceUI: {e.Message}");
            }
        }
    }
}