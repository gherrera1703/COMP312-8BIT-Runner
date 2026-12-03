using UnityEngine;

public class HitAfterimage : MonoBehaviour
{
    private SpriteRenderer visual;
    private float started;
    public static void Spawn(SpriteRenderer source)
    {
        var go = new GameObject("Knockback Afterimage");
        go.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
        go.transform.localScale = source.transform.lossyScale;
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = source.sprite; renderer.flipX = source.flipX;
        renderer.sharedMaterial = source.sharedMaterial;
        renderer.sortingLayerID = source.sortingLayerID;
        renderer.sortingOrder = source.sortingOrder - 1;
        renderer.color = new Color(1f, 0.7f, 0.35f, 0.32f);
        var effect = go.AddComponent<HitAfterimage>();
        effect.visual = renderer; effect.started = Time.time;
        Destroy(go, 0.16f);
    }
    void Update()
    {
        var color = visual.color;
        color.a = Mathf.Lerp(0.32f, 0f, (Time.time - started) / 0.16f);
        visual.color = color;
    }
}
