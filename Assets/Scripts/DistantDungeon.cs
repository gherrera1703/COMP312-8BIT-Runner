using UnityEngine;

[DefaultExecutionOrder(110)]
public class DistantDungeon : MonoBehaviour
{
    public Camera view;
    public float approachStart = 45f;
    public float approachEnd = 110f;
    private SpriteRenderer artwork;
    void Awake() { artwork = GetComponent<SpriteRenderer>(); }
    void LateUpdate()
    {
        if (view == null) return;
        float progress = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(approachStart, approachEnd, view.transform.position.x));
        transform.position = new Vector3(view.transform.position.x + Mathf.Lerp(9f, 3.5f, progress), view.transform.position.y + 2f, 8f);
        transform.localScale = Vector3.one * Mathf.Lerp(0.65f, 1.5f, progress);
        if (artwork != null) artwork.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.22f, 0.95f, progress));
    }
}
