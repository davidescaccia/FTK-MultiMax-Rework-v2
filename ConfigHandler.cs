using BepInEx.Configuration;
using BepInEx;
using System.IO;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace FTK_MultiMax_Rework_v2 {
    public static class ConfigHandler {
        public static ConfigEntry<int> MaxPlayersConfig { get; private set; }

        public static void InitializeConfig() {
            string configFilePath = Path.Combine(Paths.ConfigPath, "MultiMaxRework.cfg");
            var configFile = new ConfigFile(configFilePath, true);

            MaxPlayersConfig = configFile.Bind("General",
                                               "MaxPlayers",
                                               5,
                                               "The max number of players");

            if (!File.Exists(configFilePath)) {
                configFile.Save();
            }
        }

        private const int MinPlayers = 3;
        private const int MaxPlayers = 5;

        public static void InitializeMaxPlayers() {
            if (MaxPlayersConfig != null) {
                int raw = MaxPlayersConfig.Value;
                int clamped = Mathf.Clamp(raw, MinPlayers, MaxPlayers);
                if (clamped != raw) {
                    Debug.LogWarning($"[MultiMaxReworkV2] MaxPlayers config value {raw} out of valid range [{MinPlayers}–{MaxPlayers}], clamped to {clamped}");
                }
                GameFlowMC.gMaxPlayers = clamped;
                GameFlowMC.gMaxEnemies = GameFlowMC.gMaxPlayers;
                uiQuickPlayerCreate.Default_Classes = new int[GameFlowMC.gMaxPlayers];
            } else {
                Debug.LogError("maxPlayersConfig is not initialized!");
            }
        }
    }
}
