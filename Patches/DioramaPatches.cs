using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FTK_MultiMax_Rework_v2.PatchHelpers;
using UnityEngine;
using static FTK_MultiMax_Rework_v2.Main;
using static FTK_MultiMax_Rework_v2.PatchHelpers.PatchPositions;
using Object = UnityEngine.Object;

namespace FTK_MultiMax_Rework_v2.Patches
{
    [PatchType(typeof(Diorama))]
    public class DioramaPatches
    {
        [PatchMethod("_resetTargetQueue")]
        [PatchPosition(Prefix)]
        public static void DummySlide()
        {
            DummyAttackSlide[] attackSlides = Object.FindObjectsOfType<DummyAttackSlide>();
            foreach (DummyAttackSlide dummyAttackSlide in attackSlides)
            {

                // 1000 Seems like a lot... The default value is 3 for god's sake
                // [Polars Bear] TODO: Fix
                if (dummyAttackSlide.m_Distances.Length < 1000)
                {
                    float[] newDistances = new float[1000];

                    Array.Copy(dummyAttackSlide.m_Distances, newDistances, dummyAttackSlide.m_Distances.Length);

                    dummyAttackSlide.m_Distances = newDistances;

                    Log(dummyAttackSlide.m_Distances);
                }
            }
        }

        [PatchMethod("SetupTargets")]
        [PatchPosition(Postfix)]
        public static void SortTargets(ref List<Transform> _targetList)
        {
            if (_targetList == null || _targetList.Count < 2)
                return;

            try
            {
                for (int j = 0; j < GameFlowMC.gMaxPlayers; j++)
                {
                    for (int i = 0; i < _targetList.Count - 1; i++)
                    {
                        Transform target = _targetList[i];
                        if (target == null || !target.name.Contains("Player "))
                            continue;

                        Transform next = _targetList[i + 1];
                        if (next == null || !next.name.Contains("Player "))
                            continue;

                        var targetMatch = Regex.Match(target.name, "\\d+");
                        var nextMatch = Regex.Match(next.name, "\\d+");

                        if (!targetMatch.Success || !nextMatch.Success)
                            continue;

                        if (!int.TryParse(targetMatch.Value, out int targetIndex) ||
                            !int.TryParse(nextMatch.Value, out int nextIndex))
                            continue;

                        // Crescent: 1-2-3-4-5-...
                        if (targetIndex > nextIndex)
                        {
                            _targetList[i] = next;
                            _targetList[i + 1] = target;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log($"[MultiMax] SortTargets error: {e.Message}");
            }
        }
    }
}