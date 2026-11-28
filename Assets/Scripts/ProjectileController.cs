
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    private bool isBulletMoving = false;

    [SerializeField]
    private float bulletSpeed = 5f;

    [SerializeField]
    private float bulletLifetime = 5f;

    [SerializeField]
    private LayerMask collisionLayers;

    private float travelSpeed;

    void Update()
    {
        //Bullet is moved to the right
        if (isBulletMoving)
        {
            transform.Translate(Vector2.right * travelSpeed * Time.deltaTime, Space.Self);
        }
    }

    // Initializes the projectile's movement
    public void moveBullet(float s)
    {
        travelSpeed = bulletSpeed + s;
        isBulletMoving = true;

        Destroy(gameObject, bulletLifetime);
    }

    // Destroys the projectile upon hitting a valid object
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Filters the objects that destroys the bullet upon colliding
        if ((collisionLayers.value & (1 << collision.gameObject.layer)) != 0)
        {
            Destroy(gameObject);
            Debug.Log("Bullet Destroyed");
        }
    }
}
