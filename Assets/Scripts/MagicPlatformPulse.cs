using UnityEngine;

public class MagicPlatformPulse : MonoBehaviour
{
    private SpriteRenderer glow;
    void Awake() { glow = GetComponent<SpriteRenderer>(); }
    void Update()
    {
        float alpha = 0.12f + 0.1f * (0.5f + 0.5f * Mathf.Sin(Time.time * 2f + transform.position.x));
        glow.color = new Color(0.3f, 0.95f, 1f, alpha);
    }
}
