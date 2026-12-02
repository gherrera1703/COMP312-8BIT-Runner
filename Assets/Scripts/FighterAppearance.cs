using UnityEngine;

public class FighterAppearance : MonoBehaviour
{
    public bool IsActive { get; private set; }
    private FighterAnimationSet frames;
    private SpriteRenderer body;
    private SpriteRenderer original;
    private Rigidbody2D physicsBody;
    private float punchAt = float.NegativeInfinity;
    private float punchDuration;
    private float stateStarted;
    private string currentState;

    public void SetClassActive(bool fighter)
    {
        if (original == null) original = GetComponent<SpriteRenderer>();
        if (physicsBody == null) physicsBody = GetComponent<Rigidbody2D>();
        if (frames == null) frames = Resources.Load<FighterAnimationSet>("FighterAnimationSet");
        IsActive = fighter && frames != null && frames.idle != null && frames.idle.Length > 0;
        if (IsActive && body == null)
        {
            var visual = new GameObject("Fighter Artwork");
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            body = visual.AddComponent<SpriteRenderer>();
            body.sortingLayerID = original.sortingLayerID;
            body.sortingOrder = original.sortingOrder;
            body.sprite = frames.idle[0];
        }
        if (body != null) body.gameObject.SetActive(IsActive);
        currentState = null;
        punchAt = float.NegativeInfinity;
    }

    public void PlayPunch(float seconds)
    {
        punchAt = Time.time;
        punchDuration = seconds;
    }

    void LateUpdate()
    {
        if (!IsActive || body == null) return;
        body.color = original.color;
        string state = Time.time - punchAt < punchDuration ? "punch" :
            physicsBody.linearVelocity.y > 0.15f ? "jump" :
            physicsBody.linearVelocity.y < -0.15f ? "fall" :
            Mathf.Abs(physicsBody.linearVelocity.x) > 0.1f ? "run" : "idle";
        if (state != currentState) { currentState = state; stateStarted = Time.time; }
        if (state == "jump") { body.sprite = frames.jump; return; }
        if (state == "fall") { body.sprite = frames.fall; return; }
        var sequence = state == "punch" ? frames.punch : state == "run" ? frames.run : frames.idle;
        float fps = state == "punch" ? sequence.Length / punchDuration : state == "run" ? 10f : 5f;
        int index = Mathf.FloorToInt((Time.time - (state == "punch" ? punchAt : stateStarted)) * fps);
        index = state == "punch" ? Mathf.Min(index, sequence.Length - 1) : index % sequence.Length;
        body.sprite = sequence[index];
    }
}

