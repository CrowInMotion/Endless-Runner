using Unity.VisualScripting;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    //Individual fields for different weapons in the array
    [System.Serializable]
    public class WeaponSettings
    {
        public string weaponName;
        public string pickupTag;
        public GameObject equippedPrefab;
        public GameObject projectilePrefab;

        public int maxAmmo;
        public float reloadSpeed;

        public int projectileCount = 1;
        public float projectileSpread;

        public Sprite[] ammoSprites;
        public AudioClip reloadNoise;
        public AudioClip fireNoise;
    }

    [SerializeField] 
    private WeaponSettings[] weapons;

    [SerializeField]
    private Transform weaponHoldPoint;
    public GameObject gameMananger;
    private GameManager gameManagerScript;
    private AudioSource audioSource;
    private WeaponSettings currentWeapon;
    private GameObject curWeapon;
    private SpriteRenderer weaponSpriteRenderer;
    private Transform bulletSpawnPoint;
    private float timer;
    private int curAmmo;
    private int curMaxAmmo;
    private bool isReloading = false;
    private bool isReloadNoisePlaying = false;


    void Start()
    {
        gameManagerScript = gameMananger.GetComponent<GameManager>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isReloading)
        {
            timer += Time.deltaTime;

            if (!isReloadNoisePlaying)
            {
                audioSource.PlayOneShot(currentWeapon.reloadNoise);
                isReloadNoisePlaying = true;
            }

            if (timer >= currentWeapon.reloadSpeed)
            {
                completeReload();
                isReloadNoisePlaying = false;
            }
        }
    }

    // Equips a weapon when the player collides with a pickup
    public void equipGun(GameObject weapon)
    {
        if (weapon == null)
        {
            return;
        }

        foreach (WeaponSettings settings in weapons)
        {
            if (weapon.CompareTag(settings.pickupTag))
            {
                // Removes the previously equipped weapon
                if (curWeapon != null)
                {
                    Destroy(curWeapon);
                }

                // Assigns the new weapon settings
                currentWeapon = settings;

                // Resets the reload state
                timer = 0f;
                isReloading = false;

                // Creates and attaches the equipped weapon to the player
                curWeapon = Instantiate(currentWeapon.equippedPrefab);

                curWeapon.transform.position = weaponHoldPoint.position;
                curWeapon.transform.rotation = weaponHoldPoint.rotation;
                curWeapon.transform.SetParent(weaponHoldPoint, true);

                weaponSpriteRenderer = curWeapon.GetComponent<SpriteRenderer>();

                bulletSpawnPoint = curWeapon.transform.Find("BulletSpawnPoint");

                // Assigns ammunition
                curMaxAmmo = currentWeapon.maxAmmo;
                curAmmo = curMaxAmmo;

                updateWeaponSprite();

                // Removes the weapon pickup
                Destroy(weapon);

                Debug.Log("Equipped " + currentWeapon.weaponName);

                gameManagerScript.updateAmmoGUI();

                break;
            }
        }
    }

    public int getMaxAmmo()
    {
        return curMaxAmmo;
    }

    public int getCurAmmo()
    {
        return curAmmo;
    }

    public bool getIsReloading()
    {
        return isReloading;
    }

    // Determines whether the weapon can be fired
    public void filterWeapon(float s)
    {
        if (curWeapon == null || isReloading)
        {
            return;
        }

        if (curAmmo <= 0)
        {
            reloadWeapon();
            return;
        }

        moveProjectile(s);

        gameManagerScript.updateAmmoGUI();
    }

    // Determines the projectile pattern
    void moveProjectile(float s)
    {
        int count = currentWeapon.projectileCount;
        float spread = currentWeapon.projectileSpread;


        for (int i = 0; i < count; i++)
        {
            float angle = 0f;

            if (count > 1)
            {
                angle = Mathf.Lerp(-spread, spread, (float)i / (count - 1));
            }

            spawnBullet(s, angle);
        }

        // Consumes one round regardless of projectile count
        curAmmo--;

        updateWeaponSprite();

        if (curAmmo <= 0)
        {
            reloadWeapon();
        }
    }

    // Creates an individual projectile
    void spawnBullet(float s, float angle)
    {
        if (bulletSpawnPoint == null)
        {
            Debug.LogWarning("BulletSpawnPoint not found.");
            return;
        }

        audioSource.PlayOneShot(currentWeapon.fireNoise);

        GameObject firedBullet = Instantiate(currentWeapon.projectilePrefab, bulletSpawnPoint.position, Quaternion.Euler(0f, 0f, angle));

        ProjectileController firedBulletScript = firedBullet.GetComponent<ProjectileController>();

        firedBulletScript.moveBullet(s);
    }

    // Begins reloading the currently equipped weapon
    public void reloadWeapon()
    {
        if (curWeapon == null || isReloading)
        {
            return;
        }

        if (curAmmo == curMaxAmmo)
        {
            return;
        }

        timer = 0f;
        isReloading = true;

        gameManagerScript.updateAmmoGUI();
    }

    // Completes the reload process
    private void completeReload()
    {
        curAmmo = curMaxAmmo;

        timer = 0f;
        isReloading = false;

        updateWeaponSprite();

        gameManagerScript.updateAmmoGUI();

        Debug.Log("Weapon Reloaded");
        isReloadNoisePlaying = false;
}

    // Updates the sprite based on remaining ammunition
    private void updateWeaponSprite()
    {
        if (currentWeapon == null || weaponSpriteRenderer == null)
        {
            return;
        }

        if (currentWeapon.ammoSprites == null || currentWeapon.ammoSprites.Length == 0)
        {
            return;
        }

        int spriteIndex = Mathf.Clamp(curAmmo, 0, currentWeapon.ammoSprites.Length - 1);

        weaponSpriteRenderer.sprite = currentWeapon.ammoSprites[spriteIndex];
    }
}