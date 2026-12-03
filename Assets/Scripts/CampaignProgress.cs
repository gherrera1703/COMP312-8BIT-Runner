using UnityEngine;

public static class CampaignProgress
{
    public const int VaultLevel = 4;
    public const int BossLevel = 5;
    public const int LaboratoryLevel = 6;
    public static readonly string[] Scenes = { "MainLevel", "Level2", "Level3", "VaultLevel", "BossLevel", "SecretLevel" };
    public static readonly string[] Titles = { "First Steps", "High Road", "Sky Siege", "The Vault", "The Mutant", "The Laboratory" };

    // The old Level4 keys belonged to The Vault and must not count as a boss clear.
    private static string Key(int level, string kind) => level <= 3
        ? "8BitRunner.Level" + level + "." + kind
        : "8BitRunner.Scene." + Scenes[level - 1] + "." + kind;

    public static bool IsComplete(int level) => PlayerPrefs.GetInt(Key(level, "Complete"), 0) == 1;
    public static bool IsPerfect(int level) => PlayerPrefs.GetInt(Key(level, "Perfect"), 0) == 1;
    public static bool SecretUnlocked
    {
        get
        {
            for (int level = 1; level <= 3; level++)
            {
                string scene = Scenes[level - 1];
                int total = MissionInventory.TotalCoins(scene);
                if (!MissionInventory.HasCompletedLevel(level) || total <= 0 ||
                    MissionInventory.CollectedCoins(scene) < total) return false;
            }
            return true;
        }
    }
    public static bool IsUnlocked(int level) => level == VaultLevel ? SecretUnlocked : level == LaboratoryLevel ? (IsComplete(BossLevel) || MissionInventory.HasCompletedLevel(BossLevel)) : level == 1 ||
        (level > 1 && level <= Scenes.Length &&
            (IsComplete(level - 1) || MissionInventory.HasCompletedLevel(level - 1)));

    public static bool CanEnter(int level)
    {
        if (level == LaboratoryLevel)
            return MissionInventory.HasCompletedLevel(BossLevel) && MissionInventory.BossDefeated &&
                MissionInventory.HasBloodSample && MissionInventory.FundingComplete;
        return IsUnlocked(level);
    }

    public static int FundingDestination()
    {
        if (CanEnter(LaboratoryLevel)) return LaboratoryLevel;
        return MissionInventory.RemainingCoins(Scenes[BossLevel - 1]) > 0 ? BossLevel : 1;
    }

    public static void RecordCompletion(int level, int coins, int totalCoins)
    {
        if (level < 1 || level > Scenes.Length) return;
        PlayerPrefs.SetInt(Key(level, "Complete"), 1);
        // Replaying with fewer coins never takes away an earned perfect clear.
        if (totalCoins > 0 && coins >= totalCoins)
            PlayerPrefs.SetInt(Key(level, "Perfect"), 1);
        PlayerPrefs.Save();
    }
}
