using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject player;
    public TMP_Text startPromptText;
    public TMP_Text distanceText;
    public TMP_Text currentScoreText;
    public TMP_Text ammoText;

    private GUIButtonHandler menuScript;
    private PlayerController playerControllerScript;
    private WeaponManager weaponManagerScript;
    private int score;

    private float curDistance;
    private int farthestDistance;

    private bool waitingForPlayer;
    private bool isGameOverVisible;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = player.GetComponent<PlayerController>();
        weaponManagerScript = player.GetComponent<WeaponManager>();
        menuScript = GameObject.FindGameObjectWithTag("Menu").GetComponent<GUIButtonHandler>();

        curDistance = player.transform.position.x;
        farthestDistance = (int)curDistance;

        menuScript.hideAllMenus();

        waitingForPlayer = true;
        isGameOverVisible = false;
    }

    // Update is called once per frame
    void Update()
    {
        checkForPlayerMovement();
        updateDistance();
        updateAmmoGUI();
    }

    private void checkForPlayerMovement()
    {
        //Waits for the player to move before unfreezing time
        if (waitingForPlayer)
        {
            if (Input.GetAxisRaw("Horizontal") != 0)
            {
                waitingForPlayer = false;
                Time.timeScale = 1f;
                startPromptText.gameObject.SetActive(false);
            }
        }
    }

    public void gameOver()
    {
        menuScript.showGameOver();
    }

    public void updateScore(int value)
    {
        score += value;
        currentScoreText.text = "Score: " + score.ToString();
    }

    public int getScore()
    {
        return score;
    }

    public float getDistance()
    {
        return farthestDistance;
    }

    public float getDistanceMultiplier()
    {
        return 1f + (farthestDistance / 100f);
    }

    public int getFinalScore()
    {
        return Mathf.RoundToInt(score * getDistanceMultiplier());
    }

    private void updateDistance()
    {
        if (player != null)
        {
            // Store player's current position
            curDistance = player.transform.position.x;

            // Only update when the player reaches a new farthest distance
            if ((int)curDistance > farthestDistance)
            {
                farthestDistance = (int)curDistance;
                distanceText.text = farthestDistance.ToString() + "m";
            }
        }
        else
        {
            if (!isGameOverVisible)
            {
                isGameOverVisible = true;
                gameOver();
            }
        }
    }

    public void updateAmmoGUI()
    {
        ammoText.text = "Ammo: " + weaponManagerScript.getCurAmmo() + " / " + weaponManagerScript.getMaxAmmo();
    }
}
