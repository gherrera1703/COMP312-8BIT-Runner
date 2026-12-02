using System.Collections.Generic;
using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private float remainingDistance;
    private int damage;
    private bool piercing;
    private bool spent;
    private float knockback = 1f;
    private readonly HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

    public void Initialize(Vector2 heading, float travelSpeed, float range, int hitDamage,
        bool isShockwave, IEnumerable<EnemyHealth> alreadyHit = null, float knockbackMultiplier = 1f)
    {
        direction = heading.normalized;
        speed = travelSpeed;
        remainingDistance = range;
        damage = hitDamage;
        piercing = isShockwave;
        knockback = knockbackMultiplier;
        if (!piercing) BulletImpact.ApplyBullet(gameObject, direction, false);
        else
        {
            var art = Resources.Load<ProjectileArtSet>("ProjectileArtSet");
            if (art != null && art.redCrescent != null)
            {
                var renderer = GetComponent<SpriteRenderer>();
                renderer.sprite = art.redCrescent;
                renderer.color = Color.white;
                renderer.flipX = direction.x < 0f;
                transform.localScale = new Vector3(0.9f, 1.2f, 1f);
            }
        }
        if (alreadyHit != null) foreach (var enemy in alreadyHit) hitEnemies.Add(enemy);
        Destroy(gameObject, range / Mathf.Max(0.1f, speed) + 0.2f);
    }

    void FixedUpdate()
    {
        if (spent) return;
        float step = Mathf.Min(speed * Time.fixedDeltaTime, remainingDistance);
        foreach (var hit in Physics2D.CircleCastAll(transform.position, piercing ? 0.28f : 0.06f, direction, step))
        {
            var collider = hit.collider;
            if (collider.GetComponentInParent<PlayerHealth>() != null) continue;
            var enemy = collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                if (enemy.IsDead || !hitEnemies.Add(enemy)) continue;
                if (!piercing) BulletImpact.Spawn(hit.point, false);
                enemy.TakeDamage(damage, knockback, direction);
                if (!piercing) enemy.GetComponent<EnemyAppearance>()?.PlayHit(knockback > 1f);
                if (!piercing) { Stop(); return; }
            }
            else if (!collider.isTrigger)
            {
                if (!piercing) BulletImpact.Spawn(hit.point, false);
                Stop(); return;
            }
        }
        transform.position += (Vector3)(direction * step);
        remainingDistance -= step;
        if (remainingDistance <= 0f) Stop();
    }

    void Stop() { spent = true; Destroy(gameObject); }
}

