
using UnityEngine;public class BurrowEnemy : MonoBehaviour
{
    enum State { Hidden, Rising, Shooting, Hiding }
 
    [Header("References")]
    public Transform player;
    public Transform visual;
    public Transform firePoint;
    public GameObject projectilePrefab;
 
    [Header("Ranges")]
    public float popOutRange = 8f;
    public float tooCloseRange = 2.5f;
    public float rehideBuffer = 1.5f; 
 
    [Header("Movement")]
    public float exposedY = 0f;
    public float hiddenY = -1.5f;
    public float moveSpeed = 4f;
 
    [Header("Shooting")]
    public float fireRate = 1.2f;
    public float projectileSpeed = 8f;
 
    State state = State.Hidden;
    float nextFireTime;
    float retreatCooldownUntil;
 
    void Start()
    {
        player = GameObject.Find("Player").transform;
        visual = transform.Find("Sprite");
        firePoint = transform.Find("FirePoint");
        SetVisualY(hiddenY);
    }
 
    void Update()
    {
        if (player == null) return;
        float dist = Vector2.Distance(transform.position, player.position);
 
        switch (state)
        {
            case State.Hidden:
                bool farEnoughToReemerge = dist > tooCloseRange + rehideBuffer;
                if (dist <= popOutRange && farEnoughToReemerge && Time.time >= retreatCooldownUntil)
                    state = State.Rising;
                break;
 
            case State.Rising:
                if (dist <= tooCloseRange) { state = State.Hiding; break; }
                if (MoveVisualTo(exposedY)) state = State.Shooting;
                break;
 
            case State.Shooting:
                FaceTarget();
                if (dist <= tooCloseRange)
                {
                    state = State.Hiding;
                }
                else if (dist > popOutRange)
                {
                    state = State.Hiding;
                }
                else if (Time.time >= nextFireTime)
                {
                    Shoot();
                    nextFireTime = Time.time + fireRate;
                }
                break;
 
            case State.Hiding:
                if (MoveVisualTo(hiddenY))
                {
                    state = State.Hidden;
                    retreatCooldownUntil = Time.time + 1f;
                }
                break;
        }
    }
 
    void Shoot()
    {
        float dir = Mathf.Sign(player.position.x - transform.position.x);
        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        bullet.GetComponent<Projectile>().Init(new Vector2(dir, 0f), projectileSpeed);
    }
 
    void FaceTarget()
    {
        float dir = Mathf.Sign(player.position.x - transform.position.x);
        Vector3 s = visual.localScale;
        s.x = Mathf.Abs(s.x) * dir;
        visual.localScale = s;
        // keep fire point on the facing side
        Vector3 fp = firePoint.localPosition;
        fp.x = Mathf.Abs(fp.x) * dir;
        firePoint.localPosition = fp;
    }
    bool MoveVisualTo(float targetY)
    {
        Vector3 p = visual.localPosition;
        p.y = Mathf.MoveTowards(p.y, targetY, moveSpeed * Time.deltaTime);
        visual.localPosition = p;
        return Mathf.Approximately(p.y, targetY);
    }
 
    void SetVisualY(float y)
    {
        Vector3 p = visual.localPosition;
        p.y = y;
        visual.localPosition = p;
    }
 
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, popOutRange);
        Gizmos.color = Color.red;    Gizmos.DrawWireSphere(transform.position, tooCloseRange);
    }
}
 