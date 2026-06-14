using System;
using System.Collections.Generic;

namespace FTK_MultiMax_Rework_v2.Logic
{
    public static class ShopScalingLogic
    {
        public static int CalculateScaledStock(int baseStock, int playerCount)
        {
            if (playerCount <= 3)
                return baseStock;

            int delta = playerCount - 3;
            int result = baseStock + delta;
            return Math.Max(0, result);
        }

        public static int CalculateScaledCurrentStock(int currentStock, int newMaxStock, int playerCount)
        {
            if (playerCount <= 3)
                return currentStock;

            if (currentStock == 1)
                return currentStock;

            int delta = playerCount - 3;
            int result = currentStock + delta;
            result = Math.Max(0, result);
            result = Math.Min(result, newMaxStock);
            return result;
        }

        public static Dictionary<string, int> ScaleShopInventory(
            Dictionary<string, int> baseStock,
            Dictionary<string, int> currentStock,
            int playerCount)
        {
            if (playerCount <= 3 || baseStock == null)
                return currentStock ?? new Dictionary<string, int>();

            var result = new Dictionary<string, int>(currentStock ?? new Dictionary<string, int>());

            foreach (var kvp in baseStock)
            {
                int newMax = CalculateScaledStock(kvp.Value, playerCount);
                int current = result.ContainsKey(kvp.Key) ? result[kvp.Key] : kvp.Value;
                result[kvp.Key] = CalculateScaledCurrentStock(current, newMax, playerCount);
            }

            return result;
        }

        public static int CalculateScaledXP(int baseXP, float xpModifier, int playerCount)
        {
            if (playerCount <= 3)
                return (int)Math.Round(baseXP * xpModifier);

            return (int)Math.Round(baseXP * xpModifier * 1.5f);
        }

        public static int CalculateScaledGold(int baseGold, float goldModifier, int playerCount)
        {
            if (playerCount <= 3)
                return (int)Math.Round(baseGold * goldModifier);

            return (int)Math.Round(baseGold * goldModifier * 1.5f);
        }
    }
}
