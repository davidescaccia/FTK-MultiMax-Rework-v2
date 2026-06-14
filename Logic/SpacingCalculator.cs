using System;

namespace FTK_MultiMax_Rework_v2.Logic
{
    public static class SpacingCalculator
    {
        public static float CalculateEvenPosition(int index, int totalCount, float width)
        {
            if (totalCount <= 1)
                return 0f;

            return -width * 0.5f + (width / (totalCount - 1)) * index;
        }

        public static float[] CalculateEvenPositions(int count, float width)
        {
            var positions = new float[count];
            for (int i = 0; i < count; i++)
            {
                positions[i] = CalculateEvenPosition(i, count, width);
            }
            return positions;
        }

        public static float CalculateTargetAlpha(int index, int maxPlayers)
        {
            if (maxPlayers <= 1)
                return 0f;
            return (float)index / (maxPlayers - 1);
        }

        public static (float x, float y, float z) InterpolatePosition(
            (float x, float y, float z) leftMost,
            (float x, float y, float z) rightMost,
            int index,
            int maxPlayers)
        {
            float alpha = CalculateTargetAlpha(index, maxPlayers);

            float deltaX = (rightMost.x - leftMost.x) * maxPlayers / 3f;
            float deltaY = (rightMost.y - leftMost.y) * maxPlayers / 3f;
            float deltaZ = (rightMost.z - leftMost.z) * maxPlayers / 3f;

            float oldDeltaX = rightMost.x - leftMost.x;
            float oldDeltaY = rightMost.y - leftMost.y;
            float oldDeltaZ = rightMost.z - leftMost.z;

            float recenterX = (deltaX - oldDeltaX) * -0.5f;
            float recenterY = (deltaY - oldDeltaY) * -0.5f;
            float recenterZ = (deltaZ - oldDeltaZ) * -0.5f;

            return (
                leftMost.x + deltaX * alpha + recenterX,
                leftMost.y + deltaY * alpha + recenterY,
                leftMost.z + deltaZ * alpha + recenterZ
            );
        }
    }
}
