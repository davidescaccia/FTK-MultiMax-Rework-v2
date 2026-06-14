using System;

namespace FTK_MultiMax_Rework_v2.Logic
{
    public static class UILayoutCalculator
    {
        public static float CalculateHudXPosition(int turnIndex, int maxPlayers, float delta = 725f)
        {
            if (maxPlayers <= 1)
                return -delta;

            float t = turnIndex / (float)(maxPlayers - 1);
            return Lerp(-delta, delta, t);
        }

        public static float CalculateHudScale(int maxPlayers, float delta = 725f, float hudWidth = 0f, float widthOffset = 220f)
        {
            float distance = 2 * delta;
            float slotWidth = distance / maxPlayers;
            float effectiveWidth = hudWidth - widthOffset;
            if (effectiveWidth <= 0f)
                return 1f;
            return Math.Min(1f, slotWidth / effectiveWidth);
        }

        public static float CalculateCharacterCreateX(int index, int totalSlots, float leftBound = -550f, float rightBound = 550f)
        {
            if (totalSlots <= 1)
                return 0f;

            float t = index / (float)(totalSlots - 1);
            return Lerp(leftBound, rightBound, t);
        }

        public static int CalculateGoldMenuEntries(int maxPlayers)
        {
            return Math.Max(0, maxPlayers - 2);
        }

        public static int CalculateGivePopupCount(int maxPlayers)
        {
            return Math.Max(0, maxPlayers - 1);
        }

        public static int CalculateDesiredHudArraySize(int maxEnemies, int minimum = 3)
        {
            return Math.Max(maxEnemies, minimum);
        }

        public static int ClampHudIndex(int turnIndex, int arrayLength)
        {
            if (arrayLength <= 0)
                return 0;
            return Math.Max(0, Math.Min(turnIndex, arrayLength - 1));
        }

        private static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }
    }
}
