using FTK_MultiMax_Rework_v2.PatchHelpers;
using FTK_MultiMax_Rework_v2.Utilities;
using static FTK_MultiMax_Rework_v2.PatchHelpers.PatchPositions;

namespace FTK_MultiMax_Rework_v2.Patches
{
    [PatchType(typeof(DummyAttackSlide))]
    public class DummyAttackSlideExpandPatch
    {
        [PatchMethod("SetMidPoint")]
        [PatchPosition(Prefix)]
        public static void ExpandDistances(ref DummyAttackSlide __instance)
        {
            AttackSlideUtils.EnsureDistancesCapacity(__instance, GameFlowMC.gMaxPlayers);
        }
    }
}
