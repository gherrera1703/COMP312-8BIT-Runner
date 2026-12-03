using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BossHealth), typeof(BossAttack))]
public sealed class BossPlatformMovement : MonoBehaviour
{
    public Vector2[] landingPositions = new Vector2[0];
    [Min(0.2f)] public float hopDuration = 1.25f;
    [Min(0f)] public float jumpHeight = 1.5f;
    [Min(0.2f)] public float pauseBetweenHops = 2.8f;

    public bool IsHopping { get; private set; }
    private Rigidbody2D body;
    private BossHealth health;
    private BossAttack combat;
    private BossAnimation animation;
    private Vector2 home;
    private Vector2 departure;
    private Vector2 destination;
    private float elapsed;
    private float nextHopAt;
    private int waypoint;
    private int direction = 1;
    private bool engaged;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<BossHealth>();
        combat = GetComponent<BossAttack>();
        animation = GetComponent<BossAnimation>();
        home = body.position;
    }

    void FixedUpdate()
    {
        if (health.IsDefeated || !combat.EncounterActive)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }
        if (!engaged)
        {
            engaged = true;
            nextHopAt = Time.time + pauseBetweenHops;
        }
        if (IsHopping)
        {
            float duration = hopDuration * (health.IsPhaseTwo ? 0.8f : 1f);
            elapsed += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Vector2 position = Vector2.Lerp(departure, destination, t);
            position.y += Mathf.Sin(t * Mathf.PI) * jumpHeight;
            body.MovePosition(position);
            if (t >= 1f)
            {
                IsHopping = false;
                nextHopAt = Time.time + pauseBetweenHops;
            }
            return;
        }
        body.linearVelocity = Vector2.zero;
        if (animation.IsAttacking || Time.time < nextHopAt || landingPositions.Length < 2) return;
        if (waypoint == landingPositions.Length - 1) direction = -1;
        else if (waypoint == 0) direction = 1;
        waypoint += direction;
        departure = body.position;
        destination = landingPositions[waypoint];
        elapsed = 0f;
        IsHopping = true;
    }

    public void ResetEncounter()
    {
        IsHopping = false;
        engaged = false;
        waypoint = 0;
        direction = 1;
        body.linearVelocity = Vector2.zero;
        body.position = home;
    }
}
