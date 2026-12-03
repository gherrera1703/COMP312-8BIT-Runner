using UnityEngine;

public sealed class BossBloodSample : MonoBehaviour
{
    [SerializeField] private BossHealth boss;
    [SerializeField] private PlayerHealth player;
    [SerializeField, Min(0f)] private float interactionRadius = 1.5f;
    private PlayerProgress progress;

    public bool CanCollect =>
        Time.timeScale > 0f && !player.IsGameOver && boss.DeathFinished &&
        !MissionInventory.HasBloodSample &&
        ((Vector2)(player.transform.position - transform.position)).sqrMagnitude <=
            interactionRadius * interactionRadius;

    void Awake()
    {
        progress = player.GetComponent<PlayerProgress>();
    }

    void Update()
    {
        if (!CanCollect || !Input.GetKeyDown(KeyCode.E) || !MissionInventory.TryFillSyringe()) return;
        progress.Notify("Blood sample collected!");
    }
}
