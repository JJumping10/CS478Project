using UnityEngine;

// Stationary hazard: hurts the player on contact and sticks a spine in them (damage over time).
public class Cactus : MonoBehaviour
{
    [Header("Impact")]
    public float impactDamage = 1f;
    public float hitCooldown = 1f;       // seconds before it can stick another spine

    [Header("Damage over time")]
    public float tickDamage = 0.5f;      // damage per tick, per stuck spine
    public float tickInterval = 0.5f;    // seconds between ticks
    public float spineDuration = 4f;     // how long a spine stays stuck
    public int maxSpines = 3;            // max spines stuck in the player at once
    public GameObject spinePrefab;       // small sprite that shows on the player (optional)

    [Header("Optional knockback")]
    public float knockbackForce = 0f;    // 0 = off

    float nextHitTime;

    void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < nextHitTime) return;

        Health_Script health = other.GetComponentInParent<Health_Script>();
        if (health == null) return;

        nextHitTime = Time.time + hitCooldown;

        if (impactDamage > 0f) health.TakeDamage(impactDamage);

        SpineDebuff debuff = health.GetComponent<SpineDebuff>();
        if (debuff == null) debuff = health.gameObject.AddComponent<SpineDebuff>();

        Vector2 contact = other.ClosestPoint(transform.position);
        debuff.AddSpine(spineDuration, tickDamage, tickInterval, maxSpines, spinePrefab, contact);

        if (knockbackForce > 0f)
        {
            Rigidbody2D rb = health.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                float dir = Mathf.Sign(health.transform.position.x - transform.position.x);
                rb.linearVelocity = new Vector2(dir * knockbackForce, knockbackForce * 0.5f);
            }
        }
    }
}