using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BossHealth), typeof(BossAnimation))]
public sealed class BossAttack : MonoBehaviour
{
    [SerializeField] private PlayerHealth player;
    [SerializeField] private Sprite fireballSprite;
    [SerializeField] private float arenaEntranceX = 120f;
    [SerializeField] private Vector2 muzzleOffset = new Vector2(-0.6f, -0.2f);
    [SerializeField] private float phaseTwoMuzzleHeightOffset = -0.11f;
    [SerializeField, Min(1)] private int fireballDamage = 20;
    [SerializeField, Min(0.1f)] private float fireballSpeed = 7f;
    [SerializeField, Min(0.1f)] private float phaseOneInterval = 2.5f;
    [SerializeField, Min(0.1f)] private float phaseTwoInterval = 4f;
    [SerializeField, Min(0f)] private float phaseTwoWarning = 0.45f;
    [SerializeField, Min(1f)] private float phaseTwoShotInterval = 1f;
    [SerializeField, Min(0f)] private float phaseTwoRecoveryAfterArrival = 0.85f;

    private readonly List<GameObject> fireballs = new List<GameObject>();
    private BossHealth health;
    private BossAnimation presentation;
    private Material fireballMaterial;
    private float nextAttackAt;
    private Vector2 shotDirection;
    private float nextFollowUpAimAt = float.PositiveInfinity;
    private bool started;

    void Awake()
    {
        health = GetComponent<BossHealth>();
        presentation = GetComponent<BossAnimation>();
        fireballMaterial = GetComponent<SpriteRenderer>().sharedMaterial;
    }

    void OnEnable()
    {
        if (player != null) player.Respawned += OnPlayerRespawn;
    }

    void OnDisable()
    {
        if (player != null) player.Respawned -= OnPlayerRespawn;
        ClearAttack();
    }

    void Update()
    {
        if (player.IsGameOver)
        {
            StopEncounter();
            presentation.ResetToIdle();
            return;
        }
        if (Time.timeScale <= 0f || !ClassSelection.HasSelection || health.IsDefeated) return;

        if (Time.time >= nextFollowUpAimAt)
        {
            LockAim(PhaseTwoMuzzle);
            nextFollowUpAimAt = float.PositiveInfinity;
        }

        if (player.transform.position.x < arenaEntranceX || presentation.IsAttacking) return;

        if (!started)
        {
            started = true;
            nextAttackAt = Time.time + phaseOneInterval;
            return;
        }
        if (Time.time < nextAttackAt) return;

        if (health.IsPhaseTwo)
        {
            nextAttackAt = Time.time + phaseTwoInterval;
            LockAim(PhaseTwoMuzzle);
            presentation.PlayAttack(true, FirePhaseTwoCue, phaseTwoShotInterval);
        }
        else
        {
            nextAttackAt = Time.time + phaseOneInterval;
            LockAim(muzzleOffset);
            presentation.PlayAttack(false, FirePhaseOneCue);
        }
    }

    private void FirePhaseOneCue(int slot)
    {
        if (slot == BossAnimation.PhaseOneFireSlot) SpawnFireball(muzzleOffset);
    }

    private void FirePhaseTwoCue(int slot)
    {
        if (!BossAnimation.IsPhaseTwoFireSlot(slot)) return;

        nextFollowUpAimAt = float.PositiveInfinity;
        SpawnFireball(PhaseTwoMuzzle);
        if (slot != BossAnimation.PhaseTwoLastFireSlot)
        {
            nextFollowUpAimAt = Time.time + Mathf.Max(0f,
                presentation.PhaseTwoShotSpacing(phaseTwoShotInterval) - phaseTwoWarning);
            return;
        }

        // Leave time to land after the last projectile reaches the player's current range.
        float targetX = Mathf.Max(arenaEntranceX, player.transform.position.x);
        float travel = Mathf.Max(0f, (transform.position.x + muzzleOffset.x - targetX) / fireballSpeed);
        nextAttackAt = Mathf.Max(nextAttackAt, Time.time + travel + phaseTwoRecoveryAfterArrival);
    }

    private Vector2 PhaseTwoMuzzle => new Vector2(muzzleOffset.x, phaseTwoMuzzleHeightOffset);

    private void LockAim(Vector2 muzzle)
    {
        Vector2 origin = (Vector2)transform.position + muzzle;
        Vector2 target = player.transform.position;
        // Aim once like the ranged guards, but keep repeated shots low enough to jump over.
        target.y = Mathf.Clamp(target.y, origin.y - 0.12f, origin.y + 0.12f);
        target.x = Mathf.Min(target.x, origin.x - 0.25f);
        shotDirection = (target - origin).normalized;
    }

    private void SpawnFireball(Vector2 offset)
    {
        if (!enabled || health.IsDefeated || player.IsGameOver) return;
        fireballs.RemoveAll(shot => shot == null);
        var fireball = new GameObject("Boss Fireball");
        fireball.transform.position = transform.position + (Vector3)offset;
        AddFireballPart(fireball.transform, "Flame", 0.28f, new Color(1f, 0.24f, 0.04f), 10);
        AddFireballPart(fireball.transform, "Core", 0.14f, new Color(1f, 0.9f, 0.48f), 11);
        fireballs.Add(fireball);
        float lifetime = Mathf.Max(0.1f, (fireball.transform.position.x - arenaEntranceX) / fireballSpeed);
        fireball.AddComponent<EnemyProjectile>().Initialize(shotDirection, fireballSpeed, fireballDamage, lifetime);
    }

    private void AddFireballPart(Transform parent, string partName, float size, Color color, int order)
    {
        var part = new GameObject(partName);
        part.transform.SetParent(parent, false);
        part.transform.localScale = new Vector3(size, size, 1f);
        var visual = part.AddComponent<SpriteRenderer>();
        visual.sprite = fireballSprite;
        visual.sharedMaterial = fireballMaterial;
        visual.color = color;
        visual.sortingOrder = order;
    }

    private void OnPlayerRespawn()
    {
        if (health.IsDefeated) return;
        ClearAttack();
        started = false;
        health.ResetEncounter();
    }

    public void StopEncounter()
    {
        enabled = false;
    }

    private void ClearAttack()
    {
        nextFollowUpAimAt = float.PositiveInfinity;
        foreach (var shot in fireballs)
        {
            if (shot == null) continue;
            shot.SetActive(false);
            Destroy(shot);
        }
        fireballs.Clear();
    }
}
