using UnityEngine;

public class EnemyProjectileController : MonoBehaviour
{
    [SerializeField]
    private float bulletSpeed = 5f;

    [SerializeField]
    private LayerMask collisionLayers;

    void Update()
    {
        transform.Translate(Vector2.down * bulletSpeed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);

            Debug.Log("Player hit by enemy projectile");
        }
        else if ((collisionLayers.value &
                 (1 << collision.gameObject.layer)) != 0)
        {
            Destroy(gameObject);

            Debug.Log("Enemy projectile destroyed");
        }
    }
}
