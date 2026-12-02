using UnityEngine;

public class CheckpointBeacon : MonoBehaviour
{
    public Checkpoint checkpoint;
    private SpriteRenderer artwork;
    void Awake() { artwork = GetComponent<SpriteRenderer>(); }
    void Update()
    {
        if (checkpoint == null) return;
        artwork.color = checkpoint.IsActivated ? new Color(0.65f, 1f, 0.72f) :
            Color.Lerp(new Color(0.72f, 0.85f, 0.95f), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.time * 2f));
    }
}
