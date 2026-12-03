
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    // Maximum health the enemy can have
    public int maxHealth = 100;

    // Current health remaining
    public int currentHealth;
    public virtual bool IsDead { get; protected set; }

    // Controls how far the enemy gets pushed
    public float knockbackForce = 5f;

    // Controls how high the enemy jumps when hit
    public float knockbackUpwardForce = 2f;

    // Stores the enemy's Rigidbody2D
    private Rigidbody2D rb;

    // Stores the enemy's patrol and chase script
    private EnemyPatrol enemyPatrol;

    // Runs when the game starts
    void Start()
    {
        // Give the enemy full health
        currentHealth = maxHealth;

        // Find the enemy's physics component
        rb = GetComponent<Rigidbody2D>();

        // Find the enemy's patrol script
        enemyPatrol = GetComponent<EnemyPatrol>();
    }

    // Runs whenever the enemy takes damage
    public void TakeDamage(int damage)
    {
        TakeDamage(damage, 1f);
    }

    public virtual void TakeDamage(int damage, float knockbackMultiplier, Vector2? impactDirection = null)
    {
        if (IsDead || damage <= 0) return;
        GameAudio.Play(GameSound.Impact);
        // Reduce the enemy's health
        currentHealth = Mathf.Max(0, currentHealth - damage);
        FloatingFeedback.Show(transform.position + Vector3.up, "-" + damage, Color.yellow);

        // Display remaining health
        Debug.Log("Enemy Health: " + currentHealth);

        // Destroy the enemy if its health reaches zero
        if (currentHealth <= 0)
        {
            Debug.Log("Enemy defeated!");
            Die();
            return;
        }

        GetComponent<EnemyAppearance>()?.PlayHit(knockbackMultiplier > 1f);

        // Find the player to determine knockback direction
        GameObject player = GameObject.Find("Player");

        // Only apply knockback when required components exist
        if (player != null && rb != null)
        {
            // Pause the enemy's patrol and chase movement
            if (enemyPatrol != null)
            {
                enemyPatrol.StartKnockback();
            }

            // Determine which direction is away from the player
            float direction = impactDirection.HasValue && Mathf.Abs(impactDirection.Value.x) > 0.01f
                ? Mathf.Sign(impactDirection.Value.x)
                : transform.position.x >= player.transform.position.x ? 1f : -1f;

            // Clear existing velocity before knockback
            rb.linearVelocity = Vector2.zero;

            // Push the enemy backward and upward
            rb.AddForce(
                new Vector2(
                    direction * knockbackForce * knockbackMultiplier,
                    knockbackUpwardForce * knockbackMultiplier
                ),
                ForceMode2D.Impulse
            );
        }
    }
    private void Die()
    {
        IsDead = true;
        var attack = GetComponent<EnemyAttack>();
        if (attack != null) attack.enabled = false;
        if (enemyPatrol != null) enemyPatrol.enabled = false;
        foreach (Transform child in transform)
            if (child.name != "Enemy Artwork") child.gameObject.SetActive(false);
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, Mathf.Min(0f, rb.linearVelocity.y));
            rb.angularVelocity = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }
        // Keep ground collisions so bodies settle, but let characters walk through them.
        foreach (var own in GetComponentsInChildren<Collider2D>())
        {
            foreach (var other in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
                if (other != this)
                    foreach (var collider in other.GetComponentsInChildren<Collider2D>())
                        Physics2D.IgnoreCollision(own, collider);
            foreach (var player in Object.FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None))
                foreach (var collider in player.GetComponentsInChildren<Collider2D>())
                    Physics2D.IgnoreCollision(own, collider);
        }
        GetComponent<EnemyAppearance>()?.PlayDeath();
    }
}

