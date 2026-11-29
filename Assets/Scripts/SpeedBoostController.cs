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

            Transform powerUpHoldPoint = null;

            foreach (Transform child in player.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == "PowerUpHoldPoint")
                {
                    powerUpHoldPoint = child;
                    break;
                }
            }

            playerControllerScript.movementSpeed += speedBoost;

            //The collectible is attached to the player's powerUpHoldpoint child on the hand
            //This allows this collectible to keep track of the effect fall off
            transform.position = powerUpHoldPoint.position;
            transform.rotation = powerUpHoldPoint.rotation;
            transform.SetParent(powerUpHoldPoint, true);

            isActive = true;

            GameObject gameManager = GameObject.FindGameObjectWithTag("GameManager");
            GameManager gameManagerScript = gameManager.GetComponent<GameManager>();

            gameManagerScript.updateScore(value, this.gameObject.transform);
        }
    }

    //Removes boost after the fall off point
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
