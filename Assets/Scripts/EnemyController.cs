using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class EnemyController : MonoBehaviour
{
    [SerializeField]
    private float movementSpeed;

    [SerializeField]
    private int value;

    private GameObject gameManager;
    private GameManager gameManagerScript;

    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameManager");
        gameManagerScript = gameManager.GetComponent<GameManager>();

        //Enemy is moved to left
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.left * movementSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Destroys this enemy object if touching a projectile
        if (collision.gameObject.CompareTag("Projectile"))
        {
            gameManagerScript.updateScore(value, this.gameObject.transform);

            Destroy(this.gameObject);
        }
    }
}
