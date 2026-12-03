using UnityEngine;

[RequireComponent(typeof(BossAnimation))]
public sealed class BossHealth : EnemyHealth
{
    [SerializeField] private Collider2D arenaBoundary;
    [SerializeField] private SpriteRenderer playerVisual;
    [SerializeField] private GameObject healthBar;
    [SerializeField] private int corpseSortingOffset = -1;
    [SerializeField, Min(0)] private int contactDamage = 20;

    public override bool IsDead { get => IsDefeated; protected set { } }

    private BossAnimation presentation;
    private BossAttack attack;

    public bool IsDefeated { get; private set; }
    public bool RestoredCorpse { get; private set; }
    public bool IsPhaseTwo => currentHealth > 0 && currentHealth * 2L < maxHealth;
    public bool DeathFinished => IsDefeated && presentation.DeathFinished;

    void Awake()
    {
        presentation = GetComponent<BossAnimation>();
        attack = GetComponent<BossAttack>();
        currentHealth = maxHealth;
    }

    void OnCollisionEnter2D(Collision2D collision) => DamageTouchingPlayer(collision);
    void OnCollisionStay2D(Collision2D collision) => DamageTouchingPlayer(collision);

    private void DamageTouchingPlayer(Collision2D collision)
    {
        if (IsDefeated) return;
        var player = collision.collider.GetComponentInParent<PlayerHealth>();
        if (player == null || player.IsInvincible) return;
        player.TakeDamage(contactDamage, player.transform.position.x - transform.position.x);
    }

    public override void TakeDamage(int damage, float knockbackMultiplier, Vector2? impactDirection = null)
    {
        if (IsDefeated || damage <= 0) return;

        GameAudio.Play(GameSound.Impact);
        currentHealth = Mathf.Max(0, currentHealth - damage);
        FloatingFeedback.Show(transform.position + Vector3.up, "-" + damage, Color.yellow);
        if (currentHealth > 0)
        {
            presentation.PlayHurt(IsPhaseTwo);
            return;
        }

        MissionInventory.MarkBossDefeated();
        DisableCombat();
        presentation.PlayDeath();
    }

    public void RestoreCorpse()
    {
        if (IsDefeated) return;
        RestoredCorpse = true;
        currentHealth = 0;
        DisableCombat();
        presentation.HoldDead();
    }

    private void DisableCombat()
    {
        IsDefeated = true;
        attack.StopEncounter();
        foreach (var bodyCollider in GetComponentsInChildren<Collider2D>())
            bodyCollider.enabled = false;
        arenaBoundary.enabled = false;
        if (healthBar != null) healthBar.SetActive(false);

        var visual = GetComponent<SpriteRenderer>();
        visual.sortingLayerID = playerVisual.sortingLayerID;
        visual.sortingOrder = playerVisual.sortingOrder + Mathf.Min(-1, corpseSortingOffset);
    }

    public void ResetEncounter()
    {
        if (IsDefeated) return;
        // Losing a life resets the encounter's position and attacks, while preserving damage dealt.
        presentation.ResetToIdle();
        arenaBoundary.enabled = true;
    }
}
