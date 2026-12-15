using System;
using UnityEngine;

namespace FTK_MultiMax_Rework_v2.Utilities
{
    public static class AttackSlideUtils
    {
        public static void EnsureDistancesCapacity(DummyAttackSlide slide, int requiredSize)
        {
            if (slide == null || requiredSize <= 0) return;
            if (slide.m_Distances != null && slide.m_Distances.Length >= requiredSize) return;

            float[] old = slide.m_Distances;
            slide.m_Distances = new float[requiredSize];
            if (old != null)
                Array.Copy(old, slide.m_Distances, Math.Min(old.Length, slide.m_Distances.Length));
        }

        public static DummyAttackSlide EnsureComponent(EnemyDummy dummy)
        {
            if (dummy == null) return null;
            var slide = dummy.GetComponent<DummyAttackSlide>();
            if (slide == null)
                slide = dummy.gameObject.AddComponent<DummyAttackSlide>();
            return slide;
        }

        public static void RebuildDistances(DummyAttackSlide slide, Transform enemyTransform, Diorama diorama)
        {
            if (slide == null || diorama?.m_PlayerTargets == null) return;

            int playerCount = diorama.m_PlayerTargets.Count;
            if (playerCount <= 0) return;

            slide.m_Distances = new float[playerCount];
            for (int i = 0; i < playerCount; i++)
            {
                var playerTarget = diorama.m_PlayerTargets[i];
                slide.m_Distances[i] = Vector3.Distance(
                    enemyTransform.position,
                    playerTarget.position
                ) * diorama.m_AttackDistanceScale;
            }
        }
    }
}
