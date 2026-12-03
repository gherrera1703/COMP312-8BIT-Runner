using UnityEngine;

[DefaultExecutionOrder(50)]
public class PlayerProgress : MonoBehaviour
{
    public int Coins { get; private set; }
    public int TotalCoins { get; private set; }
    public string Message { get; private set; }
    public float MessageUntil { get; private set; }
    public int UpgradeThreshold => Mathf.CeilToInt(TotalCoins * 0.5f);

    void Start()
    {
        string scene = gameObject.scene.name;
        TotalCoins = MissionInventory.TotalCoins(scene);
        Coins = MissionInventory.CollectedCoins(scene);
        ApplyEarnedUpgrade();
    }

    public void AddCoin()
    {
        Coins++;
        ApplyEarnedUpgrade();
    }

    private void ApplyEarnedUpgrade()
    {
        if (TotalCoins > 0 && Coins >= UpgradeThreshold)
            GetComponent<PlayerAttack>()?.Upgrade();
    }

    public void Notify(string message, float seconds = 2f)
    {
        Message = message;
        MessageUntil = Time.time + seconds;
    }
}
