using System.Collections.Generic;
using System.Linq;
using GridEditor;

namespace FTK_MultiMax_Rework_v2.Utilities
{
    public static class EncounterExpansionUtils
    {
        // Pads the encounter to targetCount with enemies drawn from the crew pool of its
        // non-boss members, the same pool vanilla uses for overworld crews (FTK_enemyCombat.GetCrew).
        // The seed must be identical on every client: each one pads its own copy of the session.
        public static string[] ExpandEnemyTypes(string[] originalTypes, int targetCount, int seed)
        {
            if (originalTypes == null || originalTypes.Length >= targetCount)
                return originalTypes;

            var db = FTK_enemyCombatDB.GetDB();
            var sources = originalTypes
                .Select(t => db.GetEntryByStringID(t))
                .Where(e => e != null && e.CanBeRandomized() && !e.m_ID.StartsWith("mimic"))
                .ToList();
            if (sources.Count == 0)
                return originalTypes; // boss/scourge-only fight: leave as designed

            var rng = new System.Random(seed);
            var expanded = new List<string>(originalTypes);
            for (int i = 0; expanded.Count < targetCount; i++)
            {
                var pool = CrewPool(sources[i % sources.Count]);
                expanded.Add(pool[rng.Next(pool.Count)]);
            }
            return expanded.ToArray();
        }

        // Mirrors FTK_enemyCombat.GetCrew without its UnityEngine.Random call.
        private static List<string> CrewPool(FTK_enemyCombat enemy)
        {
            var pool = new List<string>();
            if (enemy.HasCrew())
            {
                int lvl = enemy.GetEnemyLevel();
                var db = FTK_enemyCombatDB.GetDB();
                foreach (var id in FTK_enemyCrewDB.GetDB().GetEntry(enemy.m_CrewOverride).m_CrewOptions)
                {
                    var crew = db.GetEntry(id);
                    int crewLvl = crew?.GetEnemyLevel() ?? -1;
                    if (crew != null && crewLvl >= lvl - 1 && crewLvl <= lvl && crew.CanBeRandomized())
                        pool.Add(crew.m_ID);
                }
                if (enemy.m_IncludeSelf)
                    pool.Add(enemy.m_ID);
            }
            if (pool.Count == 0)
                pool.Add(enemy.m_ID); // no crew defined: vanilla GetCrew also repeats the enemy itself
            return pool;
        }

        // string.GetHashCode isn't guaranteed stable across runtimes; FNV-1a is.
        public static int StableHash(string s)
        {
            unchecked
            {
                int h = (int)2166136261;
                foreach (char c in s)
                    h = (h ^ c) * 16777619;
                return h;
            }
        }
    }
}
