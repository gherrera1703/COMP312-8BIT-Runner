using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public int checkpointIndex = 1;
    public Vector2 respawnPosition;
    public SpriteRenderer flag;
    public bool healOnActivation;
    [SerializeField] private bool grantsMissionLife;
    private bool activated;
    public bool IsActivated => activated;

    void OnTriggerEnter2D(Collider2D other)
    {
        var health = other.GetComponentInParent<PlayerHealth>();
        if (health == null || activated) return;
        if (health.SetCheckpoint(checkpointIndex, respawnPosition))
        {
            activated = true;
            GameAudio.Play(GameSound.Checkpoint);
            if (healOnActivation) health.RestoreFullHealth();
            if (grantsMissionLife && MissionInventory.TryUseAlienReward())
                health.GrantAlienCheckpointLife();
            if (flag != null) flag.color = Color.green;
        }
    }
}
