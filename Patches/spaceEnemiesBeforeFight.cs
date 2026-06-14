using System;
using System.Linq;
using UnityEngine;
using FTK_MultiMax_Rework_v2.PatchHelpers;
using FTK_MultiMax_Rework_v2.Utilities;
using static FTK_MultiMax_Rework_v2.PatchHelpers.PatchPositions;
using static FTK_MultiMax_Rework_v2.Main;

namespace FTK_MultiMax_Rework_v2.Patches
{
    [PatchType(typeof(EncounterSession))]
    public static class DioramaIntroSpacingFix
    {
        [PatchMethod("InitEnemyDummiesForCombat")]
        [PatchPosition(Postfix)]
        public static void SpaceEnemiesImmediately(EncounterSession __instance)
        {
            try
            {
                var enc = __instance;
                var diorama = enc?.m_ActiveDiorama;
                if (enc == null || diorama == null) return;
                var enemies = enc.m_EnemyDummies;
                if (enemies == null || enemies.Count == 0) return;

                DioramaUtils.EnsureEnemyTargetCount(diorama, enemies.Count);

                var enemyList = EnemyQueryUtils.GetAllEnemiesOrderedByTurn(enc);
                int n = enemyList.Count;

                DioramaUtils.SpaceTargetsEvenly(diorama.m_EnemyTargets, n);
                DioramaUtils.SnapDummiesToTargets(enemyList, diorama.m_EnemyTargets);
            }
            catch (Exception e)
            {
                Debug.LogError($"[MultiMax] DioramaIntroSpacingFix error: {e}");
            }
        }
    }

    [PatchType(typeof(Diorama))]
    public static class DioramaResetQueueSpacingFix
    {
        [PatchMethod("_resetTargetQueue")]
        [PatchPosition(Postfix)]
        public static void ReapplyEvenSpacing(Diorama __instance)
        {
            try
            {
                var enc = EncounterSession.Instance;
                if (enc == null) return;
                var enemies = EnemyQueryUtils.GetAllEnemiesOrderedByTurn(enc);
                if (enemies.Count == 0) return;

                int n = enemies.Count;
                DioramaUtils.SpaceTargetsEvenly(__instance.m_EnemyTargets, n);
                for (int i = 0; i < n; i++)
                    enemies[i].m_DioramaTargetIndex = i;
            }
            catch (Exception e)
            {
                Debug.LogError($"[MultiMax] DioramaResetQueueSpacingFix error: {e}");
            }
        }
    }
}
