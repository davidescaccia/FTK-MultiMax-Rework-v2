using System.Collections.Generic;
using UnityEngine;

namespace FTK_MultiMax_Rework_v2.Utilities
{
    public static class DioramaUtils
    {
        private const float DefaultBattlefieldWidth = 6.5f;

        public static void EnsureEnemyTargetCount(Diorama diorama, int requiredCount)
        {
            if (diorama?.m_EnemyTargets == null || diorama.m_EnemyTargets.Count == 0) return;

            while (diorama.m_EnemyTargets.Count < requiredCount)
            {
                var prefab = diorama.m_EnemyTargets[0];
                var clone = Object.Instantiate(prefab, prefab.parent);
                clone.name = $"Enemy Target {diorama.m_EnemyTargets.Count}";
                diorama.m_EnemyTargets.Add(clone);
            }
        }

        public static void SpaceTargetsEvenly(List<Transform> targets, int count, float width = DefaultBattlefieldWidth)
        {
            if (targets == null || count <= 0) return;

            for (int i = 0; i < count && i < targets.Count; i++)
            {
                float x = (count == 1) ? 0f : (-width * 0.5f + (width / (count - 1)) * i);
                var t = targets[i];
                t.localPosition = new Vector3(x, t.localPosition.y, t.localPosition.z);
            }
        }

        public static void SnapDummiesToTargets(List<EnemyDummy> enemies, List<Transform> targets)
        {
            if (enemies == null || targets == null) return;

            int count = Mathf.Min(enemies.Count, targets.Count);
            for (int i = 0; i < count; i++)
            {
                var dummy = enemies[i];
                var target = targets[i];
                if (dummy == null || target == null) continue;

                dummy.transform.position = target.position;
                dummy.transform.rotation = target.rotation;
                dummy.m_DioramaTargetIndex = i;
            }
        }
    }
}
