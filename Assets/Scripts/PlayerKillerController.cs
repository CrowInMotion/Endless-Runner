
using UnityEngine;

public class PlayerKillerController : MonoBehaviour
{
    public Transform player;

    [SerializeField]
    private float maxLeadDistance = 20f;

    [SerializeField]
    private float catchUpSpeed = 3f;

    [SerializeField]
    private LayerMask destructibleLayers;

    private float initialSpeed;
    private float movementSpeed;
    private float initialY;
    private float leadDistance;

    private GameObject gameManager;
    private GameManager gameManagerScript;

    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameManager");
        gameManagerScript = gameManager.GetComponent<GameManager>();
        initialSpeed = player.GetComponent<PlayerController>().movementSpeed;
        movementSpeed = initialSpeed;

        initialY = transform.position.y;
    }

    void Update()
    {
        movePlayerKiller();
    }

    private void movePlayerKiller()
    {
        if (player)
        {
            //Calculates the player follow speed
            leadDistance = player.position.x - transform.position.x;

            if (leadDistance > maxLeadDistance)
            {
                movementSpeed = initialSpeed + catchUpSpeed;
            }
            else
            {
                movementSpeed = initialSpeed;
            }

            transform.position = new Vector3(transform.position.x + movementSpeed * Time.deltaTime, initialY, transform.position.z);
        }

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //Player is destroyed when colliding
        if (collision.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
            gameManagerScript.gameOver();
        }

        //Ensure that all objects assigned within the destructible layer are destroyed
        if ((destructibleLayers.value & (1 << collision.gameObject.layer)) != 0)
        {
            Destroy(collision.gameObject);
        }
    }
}
