using System.Collections.Generic;
using System.Linq;

namespace FTK_MultiMax_Rework_v2.Utilities
{
    public static class EnemyQueryUtils
    {
        public static bool IsAlive(EnemyDummy dummy)
        {
            return dummy != null && dummy.m_IsAlive && dummy.m_CurrentHealth > 0;
        }

        public static bool AnyAlive(EncounterSession enc)
        {
            return enc?.m_EnemyDummies != null &&
                   enc.m_EnemyDummies.Values.Any(IsAlive);
        }

        public static EnemyDummy FindFirstAlive(EncounterSession enc)
        {
            if (enc?.m_EnemyDummies == null) return null;
            return enc.m_EnemyDummies.Values.FirstOrDefault(IsAlive);
        }

        public static List<EnemyDummy> GetAliveEnemies(EncounterSession enc)
        {
            if (enc?.m_EnemyDummies == null) return new List<EnemyDummy>();
            return enc.m_EnemyDummies.Values.Where(IsAlive).ToList();
        }

        public static List<EnemyDummy> GetAliveEnemiesOrdered(EncounterSession enc)
        {
            if (enc?.m_EnemyDummies == null) return new List<EnemyDummy>();
            return enc.m_EnemyDummies.Values
                .Where(IsAlive)
                .OrderBy(e => e.m_DioramaTargetIndex)
                .ToList();
        }

        public static List<EnemyDummy> GetAllEnemiesOrderedByTurn(EncounterSession enc)
        {
            if (enc?.m_EnemyDummies == null) return new List<EnemyDummy>();
            return enc.m_EnemyDummies.Values
                .Where(e => e != null)
                .OrderBy(e => e.FID.m_TurnIndex)
                .ToList();
        }

        public static bool AssignFirstAliveAsCurrent(EncounterSession enc)
        {
            var firstAlive = FindFirstAlive(enc);
            if (firstAlive == null) return false;
            enc.m_CurrentEnemy = firstAlive.FID;
            return true;
        }

        public static HashSet<FTKPlayerID> GetDeadEnemyKeys(EncounterSession enc)
        {
            if (enc?.m_EnemyDummies == null) return new HashSet<FTKPlayerID>();
            return new HashSet<FTKPlayerID>(
                enc.m_EnemyDummies
                    .Where(kv => !IsAlive(kv.Value))
                    .Select(kv => kv.Key)
            );
        }
    }
}
