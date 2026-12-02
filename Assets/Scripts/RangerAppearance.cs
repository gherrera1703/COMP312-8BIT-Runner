using UnityEngine;

// The artwork is separate from the physics body and its placeholder weapon sprite.
public class RangerAppearance : MonoBehaviour
{
    public bool IsActive { get; private set; }
    private RangerAnimationSet frames;
    private SpriteRenderer body;
    private SpriteRenderer original;
    private Rigidbody2D physicsBody;
    private float shotAt = float.NegativeInfinity;
    private float stateStarted;
    private string currentState;

    public void SetClassActive(bool ranger)
    {
        if (original == null) original = GetComponent<SpriteRenderer>();
        if (physicsBody == null) physicsBody = GetComponent<Rigidbody2D>();
        if (frames == null) frames = Resources.Load<RangerAnimationSet>("RangerAnimationSet");
        IsActive = ranger && frames != null && frames.idle != null && frames.idle.Length > 0;
        if (IsActive && body == null)
        {
            var visual = new GameObject("Ranger Artwork");
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            body = visual.AddComponent<SpriteRenderer>();
            body.sortingLayerID = original.sortingLayerID;
            body.sortingOrder = original.sortingOrder;
            body.sprite = frames.idle[0];
        }
        if (body != null) body.gameObject.SetActive(IsActive);
        currentState = null;
        shotAt = float.NegativeInfinity;
    }

    public void PlayShot() { shotAt = Time.time; }

    void LateUpdate()
    {
        if (!IsActive || body == null) return;
        // PlayerHealth still owns red flashes and invincibility blinking.
        body.color = original.color;
        string state = Time.time - shotAt < 0.24f ? "shoot" :
            physicsBody.linearVelocity.y > 0.15f ? "jump" :
            physicsBody.linearVelocity.y < -0.15f ? "fall" :
            Mathf.Abs(physicsBody.linearVelocity.x) > 0.1f ? "run" : "idle";
        if (state != currentState) { currentState = state; stateStarted = Time.time; }
        if (state == "jump") { body.sprite = frames.jump; return; }
        if (state == "fall") { body.sprite = frames.fall; return; }
        var sequence = state == "shoot" ? frames.shoot : state == "run" ? frames.run : frames.idle;
        float fps = state == "shoot" ? 20f : state == "run" ? 10f : 5f;
        int index = Mathf.FloorToInt((Time.time - stateStarted) * fps);
        if (state == "shoot") index = Mathf.Min(index, sequence.Length - 1);
        else index %= sequence.Length;
        body.sprite = sequence[index];
    }
}
