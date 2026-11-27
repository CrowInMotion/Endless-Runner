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

        GetComponent<Rigidbody2D>().linearVelocity = Vector2.left * movementSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        //Enemy moves left
        //transform.Translate(Vector2.left * movementSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Destroys this enemy object if touching a projectile
        if (collision.gameObject.CompareTag("Projectile"))
        {
            gameManagerScript.updateScore(value);

            Destroy(this.gameObject);
        }
    }
}
