using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class MissionInventory
{
    private const string SaveKey = "8BitRunner.ActiveMission.v1";

    [Serializable]
    private sealed class Mission
    {
        public int campaignLayoutVersion;
        public List<string> coins = new();
        public List<string> dialogue = new();
        public List<int> completedLevels = new();
        public bool hasBloodSample;
        public bool bossDefeated;
        public bool bossVictoryDialogueFinished;
        public bool alienRewardUsed;
        public bool fundingReturn;
        public bool controlsGuideCompleted;
        public bool completed;
        public int activeLevel = 1;
        public int playerClass = -1;
    }

    [Serializable]
    private sealed class CoinLevel
    {
        public string scene;
        public string[] coinIds;
    }

    [Serializable]
    private sealed class CoinCatalog
    {
        public CoinLevel[] levels;
    }

    private static Mission mission = new();
    private static CoinCatalog catalog;
    private static HashSet<string> allCoinIds;
    private static HashSet<string> fundingCoinIds;
    private static readonly HashSet<string> collected = new();
    private static bool persistent;

    public static bool IsPersistent => persistent;
    public static bool HasBloodSample => mission.hasBloodSample;
    public static bool BossDefeated => mission.bossDefeated;
    public static bool BossVictoryDialogueFinished =>
        mission.bossVictoryDialogueFinished || HasCompletedLevel(CampaignProgress.BossLevel);
    public static bool FundingReturn => mission.fundingReturn;
    public static bool ControlsGuideCompleted => mission.controlsGuideCompleted;
    public static bool IsCompleted => mission.completed;
    public static int ActiveLevel => mission.activeLevel;
    public static int FundingRequired { get { EnsureCatalog(); return fundingCoinIds.Count; } }
    public static int FundingCollected { get { EnsureCatalog(); return fundingCoinIds.Count(id => collected.Contains(id)); } }
    public static int RemainingFunding => FundingRequired - FundingCollected;
    public static bool FundingComplete => RemainingFunding == 0;
    public static bool IsCollected(string id) => collected.Contains(id);

    public static int TotalCoins(string scene) => CoinsFor(scene)?.Length ?? 0;

    public static int CollectedCoins(string scene)
    {
        int count = 0;
        var ids = CoinsFor(scene);
        if (ids != null)
            foreach (string id in ids)
                if (collected.Contains(id)) count++;
        return count;
    }

    public static int RemainingCoins(string scene) => TotalCoins(scene) - CollectedCoins(scene);

    private static string[] CoinsFor(string scene)
    {
        EnsureCatalog();
        return Array.Find(catalog.levels, level => level.scene == scene)?.coinIds;
    }

    private static void EnsureCatalog()
    {
        if (catalog != null) return;
        catalog = JsonUtility.FromJson<CoinCatalog>(Resources.Load<TextAsset>("CampaignCoins").text);
        allCoinIds = new HashSet<string>();
        fundingCoinIds = new HashSet<string>();
        foreach (CoinLevel level in catalog.levels)
            foreach (string id in level.coinIds)
                { allCoinIds.Add(id); if (level.scene != "VaultLevel") fundingCoinIds.Add(id); }
    }

    public static bool TryCollectCoin(string id)
    {
        EnsureCatalog();
        if (!allCoinIds.Contains(id) || !collected.Add(id)) return false;
        mission.coins.Add(id);
        Save();
        return true;
    }

    public static bool TryFillSyringe()
    {
        if (mission.hasBloodSample) return false;
        mission.hasBloodSample = true;
        Save();
        return true;
    }

    public static bool TryMarkDialogue(string id)
    {
        if (mission.dialogue.Contains(id)) return false;
        mission.dialogue.Add(id);
        Save();
        return true;
    }

    public static bool TryUseAlienReward()
    {
        if (mission.alienRewardUsed) return false;
        mission.alienRewardUsed = true;
        Save();
        return true;
    }

    public static void CompleteControlsGuide()
    {
        if (mission.controlsGuideCompleted) return;
        mission.controlsGuideCompleted = true;
        Save();
    }

    public static void MarkBossDefeated()
    {
        mission.bossDefeated = true;
        Save();
    }

    public static void CompleteBossVictoryDialogue()
    {
        mission.bossVictoryDialogueFinished = true;
        Save();
    }

    public static void BeginFundingReturn()
    {
        mission.fundingReturn = true;
        Save();
    }

    public static bool HasCompletedLevel(int level) => mission.completedLevels.Contains(level);

    public static void CompleteLevel(int level)
    {
        if (!HasCompletedLevel(level)) mission.completedLevels.Add(level);
        Save();
    }

    public static void CompleteMission()
    {
        mission.completed = true;
        Save();
    }

    public static void EnterLevel(int level)
    {
        mission.activeLevel = level;
        Save();
    }

    public static void SelectClass(PlayerClass playerClass)
    {
        mission.playerClass = (int)playerClass;
        Save();
    }

    public static bool HasSavedMission => PlayerPrefs.HasKey(SaveKey);

    public static bool Restore()
    {
        if (persistent) return true;
        if (!HasSavedMission) return false;
        Mission saved = JsonUtility.FromJson<Mission>(PlayerPrefs.GetString(SaveKey));
        if (saved == null) return false;
        // The first combined build listed the boss before the Vault. Keep its saves on the same scenes.
        if (saved.campaignLayoutVersion < 2)
        {
            saved.activeLevel = RemapCombinedLevel(saved.activeLevel);
            for (int i = 0; i < saved.completedLevels.Count; i++)
                saved.completedLevels[i] = RemapCombinedLevel(saved.completedLevels[i]);
            saved.campaignLayoutVersion = 2;
        }
        EnsureCatalog();
        mission = saved;
        collected.Clear();
        foreach (string id in mission.coins)
            if (allCoinIds.Contains(id)) collected.Add(id);
        persistent = true;
        if (Enum.IsDefined(typeof(PlayerClass), mission.playerClass))
            ClassSelection.Choose((PlayerClass)mission.playerClass);
        return true;
    }

    public static void StartNewMission()
    {
        ResetSession();
        persistent = true;
        Save();
    }

    private static void Save()
    {
        if (!persistent) return;
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(mission));
        PlayerPrefs.Save();
    }
    private static int RemapCombinedLevel(int level) => level == 4 ? 5 : level == 5 ? 4 : level;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession()
    {
        mission = new Mission { campaignLayoutVersion = 2 };
        collected.Clear();
        catalog = null;
        allCoinIds = null;
        persistent = false;
    }
}
