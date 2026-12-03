using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float lifetime = 4f;
    public float damage = 1f;
    Vector2 direction;
    float speed;

    public void Init(Vector2 dir, float spd)
    {
        direction = dir.normalized;
        speed = spd;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Health_Script health = other.GetComponentInParent<Health_Script>();
        if (health != null)
        {
            health.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}