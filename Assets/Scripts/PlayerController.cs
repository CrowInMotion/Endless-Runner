using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator playerAnimator;
    private WeaponManager weaponManager;
    public GameObject gameMananger;

    //public float defaultSpeed;
    public float movementSpeed;
    public float jumpForce;

    public int maxJumps;
    private int curJumps;

    private bool isButtonJump = false;
    private bool isWeaponEquipped = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerAnimator = transform.Find("Agent").GetComponent<Animator>();
        weaponManager = GetComponent<WeaponManager>();
        curJumps = maxJumps;
    }

    // Update is called once per frame
    void Update()
    {
        //movePlayerLateral();
        jump();
        useWeapon();
    }

    private void FixedUpdate()
    {
        movePlayer();
    }

    private void movePlayer()
    {
        float movementInput = Input.GetAxisRaw("Horizontal");

        if (movementInput != 0 && playerAnimator.GetBool("isJumping") == false)
        {
            playerAnimator.SetBool("isMoving", true);
        }

        else if (movementInput == 0)
        {
            playerAnimator.SetBool("isMoving", false);
        }

        float horizontalVelocity = (movementInput * movementSpeed);

        rb.linearVelocity = new Vector2(horizontalVelocity, rb.linearVelocityY);
    }

    private void jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Joystick1Button1) || isButtonJump)
        {
            if (curJumps != 0)
            {
                curJumps--;
                playerAnimator.SetBool("isJumping", true);
                rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
                isButtonJump = false;
            }
        }
    }

    private void useWeapon()
    {
        if (isWeaponEquipped)
        {
            if (Input.GetKeyDown(KeyCode.E) && weaponManager.getIsReloading() == false)
            {
                weaponManager.filterWeapon(movementSpeed);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
        {
            //This ensures that the player only regains jump when landing on top of an object
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.7f)
                {
                    curJumps = maxJumps;
                    playerAnimator.SetBool("isJumping", false);
                    break;
                }
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Pistol") || collision.gameObject.CompareTag("Shotgun"))
        {
            weaponManager.equipGun(collision.gameObject);
            isWeaponEquipped = true;
        }
    }
}
