using System.Collections.Generic;

namespace FTK_MultiMax_Rework_v2.Utilities
{
    public static class EncounterExpansionUtils
    {
        public static string[] ExpandEnemyTypes(string[] originalTypes, int targetCount)
        {
            if (originalTypes == null || originalTypes.Length == 0 || targetCount <= 0)
                return originalTypes;

            if (originalTypes.Length >= targetCount)
                return originalTypes;

            var expanded = new List<string>(targetCount);
            for (int i = 0; i < targetCount; i++)
            {
                expanded.Add(originalTypes[i % originalTypes.Length]);
            }
            return expanded.ToArray();
        }
    }
}
