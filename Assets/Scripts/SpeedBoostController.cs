using Unity.VisualScripting;
using UnityEngine;

public class SpeedBoostController : MonoBehaviour
{
    [SerializeField]
    private float speedBoost;
    [SerializeField]
    private int fallOff;

    [SerializeField]
    private int value;

    private GameObject player;
    PlayerController playerControllerScript;

    private float timer;

    private bool isActive = false;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //Removes the effect of the boost when falloff value is reached
        if (isActive)
        {
            timer += Time.deltaTime;

            if (timer >= fallOff)
            {      
                removeBoost();
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        //If the speedboost collectible collides with the player
        if (collision.gameObject.CompareTag("Player"))
        {
            player = collision.gameObject;
            playerControllerScript = player.GetComponent<PlayerController>();

            Transform playerPosition = player.transform;

            playerControllerScript.movementSpeed += speedBoost;

            //The collectible is attached to the player
            //This allows the collectible to keep track of the effect fall off
            this.transform.position = new Vector2(playerPosition.position.x, playerPosition.position.y);
            this.transform.SetParent(playerPosition);

            isActive = true;

            GameObject gameManager = GameObject.FindGameObjectWithTag("GameManager");
            GameManager gameManagerScript = gameManager.GetComponent<GameManager>();

            gameManagerScript.updateScore(value);
        }
    }

    private void removeBoost()
    {
        playerControllerScript.movementSpeed -= speedBoost;
        timer = 0f;

        Destroy(this.gameObject);
    }

    public int getValue()
    {
        return value;
    }
}
