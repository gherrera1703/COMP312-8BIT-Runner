using UnityEngine;

public sealed class BossLevelExit : MonoBehaviour
{
    [SerializeField] private BossHealth boss;
    [SerializeField] private Collider2D lockedDoor;
    [SerializeField] private Collider2D finishTrigger;

    [SerializeField] private bool requireBloodSample = true;
    [SerializeField] private PlayerProgress playerProgress;
    private string displayedReminder;

    public bool CanExit => boss.DeathFinished && MissionInventory.BossVictoryDialogueFinished &&
        (!requireBloodSample || MissionInventory.HasBloodSample);

    void Awake()
    {
        ApplyGate();
    }

    void Update()
    {
        if (!finishTrigger.enabled && CanExit)
        {
            ApplyGate();
            var playerCollider = playerProgress != null ? playerProgress.GetComponent<Collider2D>() : null;
            if (playerCollider != null && finishTrigger.Distance(playerCollider).isOverlapped)
                finishTrigger.GetComponent<LevelComplete>()?.TryFinish(playerCollider);
        }
        if (!boss.DeathFinished || CanExit || playerProgress == null || Time.timeScale <= 0f) return;
        Vector2 position = playerProgress.transform.position;
        bool near = (position - lockedDoor.ClosestPoint(position)).sqrMagnitude <= 0.8f * 0.8f;
        string reminder = !near ? null : MissionInventory.BossVictoryDialogueFinished
            ? "Collect the blood sample first." : "Wait for Dr. Lal to finish speaking.";
        if (reminder != null && reminder != displayedReminder) playerProgress.Notify(reminder);
        displayedReminder = reminder;
    }

    private void ApplyGate()
    {
        lockedDoor.enabled = !CanExit;
        finishTrigger.enabled = CanExit;
    }
}
