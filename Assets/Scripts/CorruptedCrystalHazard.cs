using UnityEngine;

// Decoration for the existing contact-damage trigger; PlayerHealth still owns damage.
public class CorruptedCrystalHazard : MonoBehaviour
{
    [SerializeField] private SpriteRenderer crystalArtwork;
    public Sprite sparkSprite;
    public Color glowColor = new Color(1f, 0.12f, 0.75f);
    public Color sparkColor = new Color(1f, 0.38f, 0.9f);
    private SpriteRenderer crystal;
    private SpriteRenderer glow;
    private readonly SpriteRenderer[] sparks = new SpriteRenderer[4];
    private float flashUntil;
    private float phase;

    void Awake()
    {
        crystal = crystalArtwork != null ? crystalArtwork : GetComponent<SpriteRenderer>();
        phase = transform.position.x * 0.37f;
        var halo = new GameObject("Crystal Glow");
        halo.transform.SetParent(crystal.transform, false);
        glow = halo.AddComponent<SpriteRenderer>();
        glow.sprite = crystal.sprite;
        glow.sharedMaterial = crystal.sharedMaterial;
        glow.sortingLayerID = crystal.sortingLayerID;
        glow.sortingOrder = crystal.sortingOrder - 1;
        if (sparkSprite == null) return;
        for (int i = 0; i < sparks.Length; i++)
        {
            var spark = new GameObject("Magic Spark " + (i + 1));
            spark.transform.SetParent(crystal.transform, false);
            spark.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            spark.transform.localScale = Vector3.one * 0.035f;
            sparks[i] = spark.AddComponent<SpriteRenderer>();
            sparks[i].sprite = sparkSprite;
            sparks[i].sharedMaterial = crystal.sharedMaterial;
            sparks[i].sortingLayerID = crystal.sortingLayerID;
            sparks[i].sortingOrder = crystal.sortingOrder + 1;
        }
    }

    public void Flash() { flashUntil = Time.time + 0.18f; }

    void Update()
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 2.5f + phase);
        bool flashing = Time.time < flashUntil;
        crystal.color = flashing ? Color.white : Color.Lerp(new Color(0.78f, 0.68f, 0.9f), Color.white, pulse);
        var haloColor = glowColor;
        haloColor.a = flashing ? 0.55f : Mathf.Lerp(0.08f, 0.22f, pulse);
        glow.color = haloColor;
        glow.transform.localScale = Vector3.one * (flashing ? 1.18f : Mathf.Lerp(1.04f, 1.1f, pulse));
        for (int i = 0; i < sparks.Length; i++)
        {
            if (sparks[i] == null) continue;
            float rise = Mathf.Repeat(Time.time * 0.35f + i * 0.25f + phase, 1f);
            float x = Mathf.Sin(i * 2.1f + phase + rise * 1.5f) * 0.38f;
            sparks[i].transform.localPosition = new Vector3(x, -0.05f + rise * 0.85f, 0f);
            var color = sparkColor;
            color.a = Mathf.Sin(rise * Mathf.PI) * 0.8f;
            sparks[i].color = color;
        }
    }
}
