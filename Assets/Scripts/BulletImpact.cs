using UnityEngine;

public class BulletImpact : MonoBehaviour
{
    private Sprite[] frames;
    private SpriteRenderer visual;
    private float started;
    private const float FramesPerSecond = 18f;

    private static Color Tint(bool enemy) => enemy ? new Color(1f, 0.65f, 0.38f) : Color.white;

    public static void ApplyBullet(GameObject shot, Vector2 direction, bool enemy)
    {
        var art = Resources.Load<ProjectileArtSet>("ProjectileArtSet");
        if (art == null || art.bullet == null) return;
        var renderer = shot.GetComponent<SpriteRenderer>();
        if (renderer == null) renderer = shot.AddComponent<SpriteRenderer>();
        renderer.sprite = art.bullet;
        renderer.color = Tint(enemy);
        renderer.sortingOrder = 10;
        shot.transform.localScale = Vector3.one * (enemy ? 0.8f : 0.65f);
        shot.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }

    public static void Spawn(Vector2 point, bool enemy)
    {
        GameAudio.Play(GameSound.Impact);
        var art = Resources.Load<ProjectileArtSet>("ProjectileArtSet");
        if (art == null || art.impact == null || art.impact.Length == 0) return;
        var go = new GameObject("Bullet Impact");
        go.transform.position = new Vector3(point.x, point.y, -0.2f);
        go.transform.localScale = Vector3.one * 0.7f;
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = art.impact[0];
        renderer.color = Tint(enemy);
        renderer.sortingOrder = 20;
        var animation = go.AddComponent<BulletImpact>();
        animation.frames = art.impact;
        animation.visual = renderer;
        animation.started = Time.time;
        Destroy(go, art.impact.Length / FramesPerSecond);
    }

    void Update()
    {
        int frame = Mathf.FloorToInt((Time.time - started) * FramesPerSecond);
        if (frames != null && frame < frames.Length) visual.sprite = frames[frame];
    }
}
