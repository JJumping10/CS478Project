using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public Vector2 updatedPos;
    public GameManager gameManager;
    public ItemManager itemManager;
    public Health_Script healthScript;
    private Health_Bar_UI healthBarUI;
    public float Health, MaxHealth;

    void Awake()
    {
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.instance;
        itemManager = GameManager.instance.ItemManager;
        updatedPos = new Vector2(0,0.5f);//Signify spawn
        healthScript = gameObject.GetComponent<Health_Script>();
        healthBarUI = GameObject.Find("Health Bar").GetComponent<Health_Bar_UI>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P)) RespawnPlayer();//Button to respawn the player
        if(Input.GetKeyDown(KeyCode.M)) CheatCode();//Gives player an assortment of cheats
        if(Input.GetKeyDown(KeyCode.L)) Debug.Log("Mouse position " + Camera.main.ScreenToWorldPoint(Input.mousePosition));
        if(Input.GetKeyDown(KeyCode.T)) TeleportPlayer();//Button to respawn the player
        if(Input.GetKeyDown(KeyCode.E)) gameManager.NextLevel();//end the level immediately
    }

    public void RespawnPlayer() {
        transform.position = updatedPos;    //Respawn to last position saved
        transform.rotation = new Quaternion(0,0,0,0);
        Health = 100;
        healthBarUI.Set_Health(Health);
        gameManager.AddAttempt();
    }

    public void TeleportPlayer() {
        Vector3 telePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);   //teleport player to mouse cursor
        transform.position = new Vector3(telePos.x,telePos.y,0);
    }

    public void CheatCode()//Gives the player all weapons at once
    {
        itemManager.UnlockWeapon(1);
        itemManager.UnlockWeapon(2);
        itemManager.UnlockWeapon(3);
        itemManager.UnlockWeapon(4);
    }
}
