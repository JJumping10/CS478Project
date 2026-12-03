using UnityEngine;

public class TeleportScript : MonoBehaviour
{
    public GameObject player;
    public Vector2 targetPosition;
    public bool canDamage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player") player.transform.position = targetPosition;
        if(canDamage)
        {
            GameObject player = GameObject.Find("Player"); 
            Health_Script health = player.GetComponentInParent<Health_Script>();
            health.TakeDamage(20);//Do this amount of damage to player
        }
    }
}
