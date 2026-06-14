using FTK_MultiMax_Rework_v2.PatchHelpers;
using static FTK_MultiMax_Rework_v2.PatchHelpers.PatchPositions;
using UnityEngine;
using FTK_MultiMax_Rework_v2.Logic;

namespace FTK_MultiMax_Rework_v2.Patches
{
    [PatchType(typeof(uiPlayerMainHud))]
    public class uiPlayerMainHudPatches
    {
        [PatchMethod("Update")]
        [PatchPosition(Prefix)]
        public static void PlaceUI(ref uiPlayerMainHud __instance) {
            int turnIndex = __instance.m_Cow.m_FTKPlayerID.TurnIndex;
            int gMaxPlayers = GameFlowMC.gMaxPlayers;
            
            RectTransform rectTransform = __instance.GetComponent<RectTransform>();
            float hudX = UILayoutCalculator.CalculateHudXPosition(turnIndex, gMaxPlayers);
            float hudScale = UILayoutCalculator.CalculateHudScale(gMaxPlayers, hudWidth: rectTransform.rect.width);
            
            rectTransform.anchoredPosition = new Vector2(hudX, rectTransform.anchoredPosition.y);
            rectTransform.localScale = new Vector3(hudScale, hudScale, hudScale);
        }
    }
}