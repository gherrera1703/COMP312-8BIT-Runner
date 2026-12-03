using UnityEngine;

public class EnemyAppearance : MonoBehaviour
{
    private const float DeathFramesPerSecond = 5f;
    public bool IsLizardman { get; private set; }
    private EnemyAnimationSet frames;
    private EnemyAttack combat;
    private EnemyPatrol patrol;
    private Rigidbody2D physicsBody;
    private SpriteRenderer original;
    private SpriteRenderer body;
    private Transform player;
    private float attackUntil;
    private bool dying;
    private float deathAt;
    private float hitUntil;
    private float trailUntil;
    private float nextTrailAt;

    void Awake()
    {
        combat = GetComponent<EnemyAttack>();
        patrol = GetComponent<EnemyPatrol>();
        physicsBody = GetComponent<Rigidbody2D>();
        original = GetComponent<SpriteRenderer>();
        IsLizardman = combat != null && combat.shootsProjectiles;
        frames = Resources.Load<EnemyAnimationSet>(IsLizardman ? "LizardmanAnimationSet" : "GoblinAnimationSet");
        if (frames == null || frames.idle == null) return;
        var child = transform.Find("Enemy Artwork");
        if (child == null)
        {
            child = new GameObject("Enemy Artwork").transform;
            child.SetParent(transform, false);
            child.localPosition = new Vector3(0f, -0.5f, 0f);
            child.gameObject.AddComponent<SpriteRenderer>();
        }
        body = child.GetComponent<SpriteRenderer>();
        body.sprite = frames.idle;
        body.sharedMaterial = original.sharedMaterial;
        body.sortingLayerID = original.sortingLayerID;
        body.sortingOrder = original.sortingOrder;
        original.enabled = false;
    }

    void Start()
    {
        var target = GameObject.Find("Player");
        if (target != null) player = target.transform;
    }

    public void PlayAttack() { attackUntil = Time.time + (IsLizardman ? 0.16f : 0.22f); }

    public void PlayHit(bool heavy)
    {
        if (dying) return;
        hitUntil = Time.time + 0.08f;
        if (heavy) { trailUntil = Time.time + 0.2f; nextTrailAt = Time.time; }
    }

    public float PlayDeath()
    {
        if (body == null || frames.death == null || frames.death.Length == 0) return 0f;
        dying = true;
        deathAt = Time.time;
        body.sortingOrder = original.sortingOrder - 1;
        return frames.death.Length / DeathFramesPerSecond;
    }

    void LateUpdate()
    {
        if (body == null || frames == null) return;
        if (dying)
        {
            body.color = Color.white;
            if (frames.death != null && frames.death.Length > 0)
                body.sprite = frames.death[Mathf.Min(Mathf.FloorToInt((Time.time - deathAt) * DeathFramesPerSecond), frames.death.Length - 1)];
            return;
        }
        body.color = combat.IsWindingUp ? original.color : Color.white;
        if (Time.time < trailUntil && Time.time >= nextTrailAt)
        {
            HitAfterimage.Spawn(body);
            nextTrailAt = Time.time + 0.04f;
        }
        // Hold one impact frame while physics continues to show the pushback.
        if (Time.time < hitUntil)
        {
            body.color = new Color(1f, 0.48f, 0.55f);
            return;
        }
        float range = IsLizardman ? combat.projectileRange : patrol.detectionRange;
        if (player != null && Vector2.Distance(player.position, transform.position) <= range)
            body.flipX = player.position.x < transform.position.x;
        else if (Mathf.Abs(physicsBody.linearVelocity.x) > 0.05f)
            body.flipX = physicsBody.linearVelocity.x < 0f;
        if (Time.time < attackUntil) body.sprite = frames.attack;
        else if (Mathf.Abs(physicsBody.linearVelocity.x) > 0.05f && frames.walk.Length > 0)
            body.sprite = frames.walk[Mathf.FloorToInt(Time.time * 8f) % frames.walk.Length];
        else body.sprite = frames.idle;
    }
}

