using System.Collections.Generic;
using UnityEngine;

// Added to the player automatically by the Cactus. Ticks damage while spines are stuck in.
[RequireComponent(typeof(Health_Script))]
public class SpineDebuff : MonoBehaviour
{
    class Spine
    {
        public float endTime;
        public GameObject visual;
    }

    readonly List<Spine> spines = new List<Spine>();
    Health_Script health;
    float tickDamage, tickInterval, nextTick;
    float lastHealth;

    void Awake()
    {
        health = GetComponent<Health_Script>();
        lastHealth = health.Health;
    }

    public void AddSpine(float duration, float dmgPerTick, float interval, int maxSpines,
                         GameObject prefab, Vector2 worldContactPoint)
    {
        tickDamage = dmgPerTick;
        tickInterval = interval;

        if (spines.Count == 0) nextTick = Time.time + tickInterval;

        // Already at the max: just refresh the oldest spine's timer
        if (spines.Count >= maxSpines)
        {
            spines[0].endTime = Time.time + duration;
            return;
        }

        Spine s = new Spine { endTime = Time.time + duration };
        if (prefab != null)
        {
            s.visual = Instantiate(prefab, worldContactPoint, Quaternion.Euler(0, 0, Random.Range(0f, 360f)), transform);
        }
        spines.Add(s);
    }

    void Update()
    {
        if (spines.Count == 0) { lastHealth = health.Health; return; }

        // Health went UP (player respawned or healed) -> clear the spines
        if (health.Health > lastHealth + 0.001f)
        {
            ClearAll();
            return;
        }

        // Remove expired spines
        for (int i = spines.Count - 1; i >= 0; i--)
        {
            if (Time.time >= spines[i].endTime)
            {
                if (spines[i].visual != null) Destroy(spines[i].visual);
                spines.RemoveAt(i);
            }
        }

        // Tick damage
        if (spines.Count > 0 && Time.time >= nextTick)
        {
            nextTick = Time.time + tickInterval;
            float before = health.Health;
            health.TakeDamage(tickDamage * spines.Count);

            // If that killed the player, Health_Script respawned them: health jumped back up
            if (health.Health > before) { ClearAll(); return; }
        }

        lastHealth = health.Health;
    }

    void ClearAll()
    {
        foreach (Spine s in spines)
            if (s.visual != null) Destroy(s.visual);
        spines.Clear();
        lastHealth = health.Health;
    }
}