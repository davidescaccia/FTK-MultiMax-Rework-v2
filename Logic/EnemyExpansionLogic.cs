using System;
using System.Collections.Generic;
using System.Linq;

namespace FTK_MultiMax_Rework_v2.Logic
{
    public static class EnemyExpansionLogic
    {
        private static readonly string[] DefaultForbidden =
        {
            "mimic", "boss", "scourge", "kraken", "mindlord", "snowqueen", "lavaqueen",
            "lich", "mecha", "demon", "dragon", "seaSerpent", "frostKnight"
        };

        public static bool IsForbidden(string enemyType, string[] forbidden)
        {
            if (string.IsNullOrEmpty(enemyType) || forbidden == null)
                return false;
            return forbidden.Any(f =>
                enemyType.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public static List<string> GetCloneableEnemies(string[] enemyTypes, string[] forbidden)
        {
            if (enemyTypes == null || forbidden == null)
                return new List<string>();

            return enemyTypes
                .Where(e => !IsForbidden(e, forbidden))
                .ToList();
        }

        public static string[] ExpandEnemyTypes(string[] enemyTypes, int playerCount)
        {
            return ExpandEnemyTypes(enemyTypes, playerCount, DefaultForbidden);
        }

        public static string[] ExpandEnemyTypes(string[] enemyTypes, int playerCount, string[] forbidden)
        {
            if (enemyTypes == null || enemyTypes.Length == 0)
                return enemyTypes;

            if (playerCount < 1)
                playerCount = 1;

            if (enemyTypes.Length >= playerCount)
                return enemyTypes;

            var cloneable = GetCloneableEnemies(enemyTypes, forbidden);

            if (cloneable.Count == 0)
                return enemyTypes;

            var expanded = new List<string>(enemyTypes);
            while (expanded.Count < playerCount)
            {
                string next = cloneable[expanded.Count % cloneable.Count];
                expanded.Add(next);
            }

            return expanded.ToArray();
        }

        public static string[] ExpandEnemyTypesRoundRobin(string[] originalTypes, int playerCount)
        {
            if (originalTypes == null || originalTypes.Length == 0 || playerCount < 1)
                return originalTypes;

            var result = new List<string>();
            for (int i = 0; i < playerCount; i++)
            {
                result.Add(originalTypes[i % originalTypes.Length]);
            }

            return result.ToArray();
        }
    }
}
