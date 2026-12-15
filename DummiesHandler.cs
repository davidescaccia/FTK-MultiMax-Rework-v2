using System.Collections.Generic;
using UnityEngine;
using static FTK_MultiMax_Rework_v2.Main;

namespace FTK_MultiMax_Rework_v2
{
    public class DummiesHandler
    {
        public static void CreateDummies()
        {
            Log("Making Dummies");
            List<GameObject> dummies = new List<GameObject>();

            var originalDummies = FTKHub.Instance.m_Dummies;
            // Runs on every StartGame: once expanded, indices 3-5 are no longer the vanilla enemy dummies.
            if (originalDummies.Length > 6)
            {
                Log("Dummies already expanded");
                return;
            }

            // --- Player Dummies ---
            for (int j = 0; j < Mathf.Max(3, GameFlowMC.gMaxPlayers); j++)
            {
                if (j < 3)
                {
                    dummies.Add(originalDummies[j]);
                    continue;
                }

                GameObject copy2 = Object.Instantiate(originalDummies[2], originalDummies[2].transform.parent);
                copy2.name = "Player " + (j + 1) + " Dummy";
                copy2.GetComponent<PhotonView>().viewID = 3245 + j;
                dummies.Add(copy2);
            }

            // --- Enemy Dummies ---
            for (int i = 0; i < Mathf.Max(3, GameFlowMC.gMaxEnemies); i++)
            {
                if (i < 3)
                {
                    dummies.Add(originalDummies[i + 3]);
                    continue;
                }

                GameObject copy = Object.Instantiate(originalDummies[5], originalDummies[5].transform.parent);
                copy.name = "Enemy " + (i + 1) + " Dummy";
                copy.GetComponent<PhotonView>().viewID = 3045 + i;

                dummies.Add(copy);
            }

            FTKHub.Instance.m_Dummies = dummies.ToArray();
            Log("Dummies created");
        }
    }
}
