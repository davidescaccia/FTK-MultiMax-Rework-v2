using System;
using FTK_MultiMax_Rework_v2.PatchHelpers;
using static FTK_MultiMax_Rework_v2.PatchHelpers.PatchPositions;
using static FTK_MultiMax_Rework_v2.Main;

namespace FTK_MultiMax_Rework_v2.Patches
{
    [PatchType(typeof(uiPortraitHolderManager))]
    public class uiPortraitHolderManagerPatches
    {
        [PatchMethod("Create")]
        [PatchPosition(Postfix)]
        [PatchParams(typeof(HexLand))]
        public static void AddMorePlayersToUI(ref uiPortraitHolder __result) {
            if (__result == null || __result.m_PortraitActionPoints == null || __result.m_PortraitActionPoints.Count == 0)
            {
                Log("[MultiMax] WARNING: AddMorePlayersToUI skipped — portrait holder or action points list is null/empty");
                return;
            }

            try
            {
                int currentCount = __result.m_PortraitActionPoints.Count;

                for (int i = currentCount; i < GameFlowMC.gMaxPlayers; i++) {
                    uiPortraitActionPoint newActionPoint = UnityEngine.Object.Instantiate(
                        __result.m_PortraitActionPoints[currentCount - 1],
                        __result.m_PortraitActionPoints[currentCount - 1].transform.parent
                    );
                    __result.m_PortraitActionPoints.Add(newActionPoint);
                }
            }
            catch (Exception e)
            {
                Log($"[MultiMax] ERROR in AddMorePlayersToUI: {e.Message}");
            }
        }
    }
}