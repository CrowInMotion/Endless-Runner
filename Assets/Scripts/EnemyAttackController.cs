using UnityEngine;

public class EnemyAttackController : MonoBehaviour
{
    //[SerializeField]
    //private float bulletSpeed = 5f;

    [SerializeField]
    private float fireRate = 2.5f;

    public GameObject projectile;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= fireRate)
        {
            Instantiate(projectile, this.transform);
            timer = 0f;
        }
    }
}
