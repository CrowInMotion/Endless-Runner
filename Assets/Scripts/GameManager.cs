using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class GameManager : MonoBehaviour
{
    public GameObject player;
    public Canvas hud;
    public TMP_Text startPromptText;
    public TMP_Text distanceText;
    public TMP_Text currentScoreText;
    public TMP_Text ammoText;
    public TMP_Text textBoxPrefab;

    private GUIButtonHandler menuScript;
    private WeaponManager weaponManagerScript;

    [SerializeField] private Transform scorePopups;

    private int score;

    private float curDistance;
    private int farthestDistance;

    private bool waitingForPlayer;
    private bool isGameOverVisible;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        weaponManagerScript = player.GetComponent<WeaponManager>();
        menuScript = GameObject.FindGameObjectWithTag("Menu").GetComponent<GUIButtonHandler>();
        menuScript.setGameManager(this);

        curDistance = player.transform.position.x;
        farthestDistance = (int)curDistance;

        menuScript.hideAllMenus();

        waitingForPlayer = true;
        isGameOverVisible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOverVisible)
        {
            return;
        }

        checkForPlayerMovement();
        updateDistance();

        if (player != null)
        {
            updateAmmoGUI();
        }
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
        if (isGameOverVisible)
        {
            return;
        }

        isGameOverVisible = true;

        hidePopupScores();
        menuScript.showGameOver();
    }

    public void updateScore(int value, Transform position)
    {
        //Creates the text inside the HUD
        TMP_Text valText = Instantiate(textBoxPrefab, scorePopups);

        //Time until text is destroyed
        float valTextExpire = 1.25f;

        //Converts the object's world position to a screen position
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(position.position);

        //Positions the text above the object
        valText.transform.position = screenPosition + new Vector3(0f, 30f, 0f);

        valText.text = "+" + value;

        Destroy(valText.gameObject, valTextExpire);

        score += value;
        currentScoreText.text = "Score: " + score.ToString();
    }

    public void hidePopupScores()
    {
        scorePopups.gameObject.SetActive(false);
    }

    public void showPopupScores()
    {
        scorePopups.gameObject.SetActive(true);
    }

    public void hideHUD()
    {
        hud.gameObject.SetActive(false);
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
                gameOver();
            }
        }
    }

    public void updateAmmoGUI()
    {
        ammoText.text = "Ammo: " + weaponManagerScript.getCurAmmo() + " / " + weaponManagerScript.getMaxAmmo();
    }
}
