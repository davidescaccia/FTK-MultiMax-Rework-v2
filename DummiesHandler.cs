using System;
using System.Collections.Generic;
using UnityEngine;
using static FTK_MultiMax_Rework_v2.Main;
using System.Reflection;

namespace FTK_MultiMax_Rework_v2
{
    public class DummiesHandler
    {
        public static void CreateDummies()
        {
            Log("Making Dummies");

            if (FTKHub.Instance == null)
            {
                Log("ERROR: FTKHub.Instance is null — cannot create dummies");
                return;
            }

            var originalDummies = FTKHub.Instance.m_Dummies;
            if (originalDummies == null || originalDummies.Length < 6)
            {
                Log($"ERROR: Original dummies array is invalid (null or length {originalDummies?.Length ?? 0} < 6) — cannot create dummies");
                return;
            }

            List<GameObject> dummies = new List<GameObject>();

            try
            {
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
                    var photonView = copy2.GetComponent<PhotonView>();
                    if (photonView != null)
                        photonView.viewID = 3245 + j;
                    else
                        Log($"WARNING: PhotonView missing on player dummy {j + 1}");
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
                    var photonView = copy.GetComponent<PhotonView>();
                    if (photonView != null)
                        photonView.viewID = 3045 + i;
                    else
                        Log($"WARNING: PhotonView missing on enemy dummy {i + 1}");

                    // --- Fix for cloned enemy AI crash ---
                    var ai = copy.GetComponent<EnemyDummy>();
                    if (ai != null && ai.m_AttackSchedule != null)
                    {
                        var schedule = ai.m_AttackSchedule;
                        var type = schedule.GetType();

                        var fldList = type.GetField("m_AttackTypes", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                        var fldIndex = type.GetField("m_CurrentAttackIndex", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                        if (fldList != null)
                        {
                            var list = fldList.GetValue(schedule) as System.Collections.IList;
                            if (list != null && list.Count > 0)
                            {
                                var newList = System.Activator.CreateInstance(list.GetType()) as System.Collections.IList;
                                newList.Add(list[0]);
                                fldList.SetValue(schedule, newList);

                                if (fldIndex != null)
                                    fldIndex.SetValue(schedule, 0);

                                Log($"[MultiMax] Reset attack schedule for {copy.name} (1 safe entry)");
                            }
                        }
                    }
                    dummies.Add(copy);
                }

                FTKHub.Instance.m_Dummies = dummies.ToArray();
                Log("Dummies created");
            }
            catch (Exception e)
            {
                Log($"ERROR: Failed to create dummies: {e.Message}\n{e.StackTrace}");
            }
        }

        public static GameObject CreateDummy(GameObject[] source, int index, string prefix)
        {
            if (source == null || source.Length == 0)
            {
                Log($"ERROR: CreateDummy called with null/empty source array for '{prefix}'");
                return null;
            }

            try
            {
                GameObject dummy;
                if (index < 3)
                {
                    if (index >= source.Length)
                    {
                        Log($"ERROR: CreateDummy index {index} out of range for source of length {source.Length}");
                        return null;
                    }
                    dummy = source[index];
                }
                else
                {
                    int templateIndex = Mathf.Min(2, source.Length - 1);
                    dummy = Object.Instantiate(source[templateIndex], source[templateIndex].transform.parent);
                    dummy.name = $"{prefix} {index + 1} Dummy";
                    var photonView = dummy.GetComponent<PhotonView>();
                    if (photonView != null)
                        photonView.viewID = 3245 + index;
                    else
                        Log($"WARNING: PhotonView missing on created dummy '{dummy.name}'");
                }
                return dummy;
            }
            catch (Exception e)
            {
                Log($"ERROR: CreateDummy failed for '{prefix}' index {index}: {e.Message}");
                return null;
            }
        }
    }
}
