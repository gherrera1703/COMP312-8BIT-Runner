using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class BossPlatformLeak : MonoBehaviour
{
    public Sprite liquidSprite;
    public float floorY;
    private SpriteRenderer[] drops;
    private SpriteRenderer[] splashes;
    private Bounds platform;

    void Start()
    {
        if (liquidSprite == null) return;
        platform = GetComponent<BoxCollider2D>().bounds;
        drops = new SpriteRenderer[9];
        splashes = new SpriteRenderer[3];
        for (int i = 0; i < drops.Length; i++)
            drops[i] = Piece("Falling green liquid", new Vector2(.075f, .19f), new Color(.38f, 1f, .1f, .95f));
        for (int i = 0; i < splashes.Length; i++)
            splashes[i] = Piece("Green liquid splash", new Vector2(.25f, .045f), new Color(.42f, 1f, .08f, .8f));
        var residue = Piece("Green liquid on platform", new Vector2(platform.size.x - .04f, .08f), new Color(.3f, .9f, .08f, .95f));
        // Slightly overlap the walkable surface so the liquid sits on the platform.
        residue.transform.position = new Vector3(platform.center.x, platform.max.y + .015f, -.05f);
        for (int i = 0; i < 3; i++)
        {
            float height = platform.size.y + .07f;
            var rivulet = Piece("Liquid running over platform edge", new Vector2(.065f, height), new Color(.3f, .9f, .08f, .9f));
            rivulet.transform.position = new Vector3(DripX(i), platform.max.y + .025f - height * .5f, -.05f);
        }
    }

    private SpriteRenderer Piece(string title, Vector2 size, Color tint)
    {
        var go = new GameObject(title);
        go.transform.SetParent(transform, false);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = liquidSprite;
        renderer.color = tint;
        renderer.sortingOrder = 5;
        go.transform.localScale = new Vector3(size.x / liquidSprite.bounds.size.x,
            size.y / liquidSprite.bounds.size.y, 1f);
        return renderer;
    }

    void Update()
    {
        if (drops == null) return;
        for (int i = 0; i < drops.Length; i++)
        {
            float t = Mathf.Repeat(Time.time * .8f + i * .37f + platform.center.x * .13f, 1f);
            float x = DripX(i);
            float y = Mathf.Lerp(platform.min.y - .035f, floorY + .06f, t * t);
            drops[i].transform.position = new Vector3(x, y, -.05f);
        }
        for (int i = 0; i < splashes.Length; i++)
        {
            splashes[i].transform.position = new Vector3(DripX(i), floorY + .025f, -.05f);
            var color = splashes[i].color;
            color.a = .3f + .45f * Mathf.Abs(Mathf.Sin(Time.time * 5f + i));
            splashes[i].color = color;
        }
    }
    private float DripX(int index) => platform.center.x + (index % 3 - 1) * (platform.extents.x - .07f);
}
