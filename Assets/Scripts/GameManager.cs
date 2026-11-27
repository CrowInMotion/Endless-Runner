using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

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

    private float prevDistance;
    private float curDistance;
    private int farthestDistance;

    //private bool waitingForPlayer = false;
    //private bool isGameOverVisible = false;

    private bool waitingForPlayer;
    private bool isGameOverVisible;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = player.GetComponent<PlayerController>();
        weaponManagerScript = player.GetComponent<WeaponManager>();
        menuScript = GameObject.FindGameObjectWithTag("Menu").GetComponent<GUIButtonHandler>();

        curDistance = player.transform.position.x;
        prevDistance = curDistance;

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

    public int getDistance()
    {
        return farthestDistance;
    }

    public int getFinalScore()
    {
        int finalScore = score * farthestDistance;
        return finalScore;
    }

    private void updateDistance()
    {
        if(player.gameObject != null)
        {
            //Store player current position
            curDistance = player.transform.position.x;

            //Check current position x against the previous position x
            //This prevents the distance value from being updated when player moves backwards
            if (curDistance > prevDistance)
            {
                farthestDistance = (int)curDistance;
                distanceText.text = farthestDistance.ToString() + "m";
            }

            prevDistance = curDistance;
        }

        else if(player.gameObject == null)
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
