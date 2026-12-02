using UnityEngine;

public class SwordsmanAppearance : MonoBehaviour
{
    public bool IsActive { get; private set; }
    private SwordsmanAnimationSet frames;
    private SpriteRenderer body;
    private SpriteRenderer original;
    private Rigidbody2D physicsBody;
    private float slashAt = float.NegativeInfinity;
    private float slashDuration;
    private float stateStarted;
    private string currentState;

    public void SetClassActive(bool swordsman)
    {
        if (original == null) original = GetComponent<SpriteRenderer>();
        if (physicsBody == null) physicsBody = GetComponent<Rigidbody2D>();
        if (frames == null) frames = Resources.Load<SwordsmanAnimationSet>("SwordsmanAnimationSet");
        IsActive = swordsman && frames != null && frames.idle != null && frames.idle.Length > 0;
        if (IsActive && body == null)
        {
            var visual = new GameObject("Swordsman Artwork");
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            body = visual.AddComponent<SpriteRenderer>();
            body.sortingLayerID = original.sortingLayerID;
            body.sortingOrder = original.sortingOrder;
            body.sprite = frames.idle[0];
        }
        if (body != null) body.gameObject.SetActive(IsActive);
        currentState = null;
        slashAt = float.NegativeInfinity;
    }

    public void PlaySlash(float seconds)
    {
        slashAt = Time.time;
        slashDuration = seconds;
    }

    void LateUpdate()
    {
        if (!IsActive || body == null) return;
        body.color = original.color;
        string state = Time.time - slashAt < slashDuration ? "slash" :
            physicsBody.linearVelocity.y > 0.15f ? "jump" :
            physicsBody.linearVelocity.y < -0.15f ? "fall" :
            Mathf.Abs(physicsBody.linearVelocity.x) > 0.1f ? "run" : "idle";
        if (state != currentState) { currentState = state; stateStarted = Time.time; }
        if (state == "jump") { body.sprite = frames.jump; return; }
        if (state == "fall") { body.sprite = frames.fall; return; }
        var sequence = state == "slash" ? frames.slash : state == "run" ? frames.run : frames.idle;
        float fps = state == "slash" ? sequence.Length / slashDuration : state == "run" ? 10f : 5f;
        int index = Mathf.FloorToInt((Time.time - (state == "slash" ? slashAt : stateStarted)) * fps);
        index = state == "slash" ? Mathf.Min(index, sequence.Length - 1) : index % sequence.Length;
        body.sprite = sequence[index];
    }
}
