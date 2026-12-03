using UnityEngine;

public sealed class BossArenaLighting : MonoBehaviour
{
    [SerializeField] private BossHealth boss;
    [SerializeField] private SpriteRenderer[] backgroundRenderers;
    [SerializeField, Min(0f)] private float emergencyFadeSeconds = 1.75f;
    [SerializeField, Min(0f)] private float normalFadeSeconds = 2f;
    [SerializeField, Range(0f, 1f)] private float backgroundDimming = 0.22f;
    [SerializeField, Range(0f, 1f)] private float redTintIntensity = 0.20f;

    private Color[] originalColors;
    private bool emergency;
    private bool transitioning;
    private float blend;
    private float startBlend;
    private float elapsed;

    private void Awake()
    {
        originalColors = new Color[backgroundRenderers.Length];
        for (int i = 0; i < backgroundRenderers.Length; i++)
            originalColors[i] = backgroundRenderers[i].color;
    }

    private void LateUpdate()
    {
        bool phaseTwo = boss.IsPhaseTwo;
        if (phaseTwo != emergency)
        {
            emergency = phaseTwo;
            startBlend = blend;
            elapsed = 0f;
            transitioning = true;
        }

        if (!transitioning) return;

        elapsed += Time.deltaTime;
        float duration = emergency ? emergencyFadeSeconds : normalFadeSeconds;
        float progress = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;
        blend = Mathf.SmoothStep(startBlend, emergency ? 1f : 0f, progress);
        transitioning = progress < 1f;

        float brightness = 1f - backgroundDimming * blend;
        float tint = redTintIntensity * blend;
        var filter = new Color(Mathf.Lerp(brightness, 1f, tint),
            brightness * (1f - tint), brightness * (1f - tint * 0.6f), 1f);
        for (int i = 0; i < backgroundRenderers.Length; i++)
            backgroundRenderers[i].color = originalColors[i] * filter;
    }

    private void OnDisable()
    {
        if (originalColors == null) return;
        for (int i = 0; i < backgroundRenderers.Length; i++)
            backgroundRenderers[i].color = originalColors[i];
        blend = 0f;
        emergency = false;
        transitioning = false;
    }
}
