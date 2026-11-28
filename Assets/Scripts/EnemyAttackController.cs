using UnityEngine;

public class EnemyAttackController : MonoBehaviour
{
    [SerializeField]
    private float fireRate = 2.5f;

    public GameObject projectile;
    private float timer = 0f;

    //Attack controller for the flying enemies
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
