using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GUIButtonHandler : MonoBehaviour
{
    //public GameObject menu;
    public GameObject mainMenu;
    public GameObject pauseMenu;
    public GameObject gameOverMenu;
    public GameObject continueButton;

    private bool waitingForPlayer = false;
    private bool sceneLoaded = false;
    private bool gamePaused = false;

    private GameObject gameManager;
    private GameManager gameManagerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainMenu.SetActive(true);

        //Start with pause and gameover menu's disabled
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);

        sceneLoaded = false;
    }

    // Update is called once per frame
    void Update()
    {
        //checkForPlayerMovement();
        showPauseMenu();
    }

    public void loadGame()
    {
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        mainMenu.SetActive(false);

        Debug.Log("Hide all menus");

        //need a way to ensure that this menu does not get destroyed between scene loads
        DontDestroyOnLoad(gameObject);

        SceneManager.LoadScene("Level01");

        waitingForPlayer = true;
        Time.timeScale = 0f;

        sceneLoaded = true;
    }

    public void hideAllMenus()
    {
        mainMenu.SetActive(false);
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
    }

    public void exitGame()
    {
        Application.Quit();
        Debug.Log("Exit Application..");
    }

    public void showGameOver()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameManager"); 
        gameManagerScript = gameManager.GetComponent<GameManager>();

        gameOverMenu.SetActive(true);

        Transform score = gameOverMenu.transform.Find("Score");
        TMP_Text scoreText = score.GetComponent<TMP_Text>();

        Transform distance = gameOverMenu.transform.Find("Distance");
        TMP_Text distanceText = distance.GetComponent<TMP_Text>();

        Transform finalScore = gameOverMenu.transform.Find("FinalScore");
        TMP_Text finalScoreText = finalScore.GetComponent<TMP_Text>();

        scoreText.text = "Score: " + gameManagerScript.getScore();
        distanceText.text = "Distance Bonus: x " + gameManagerScript.getDistance();
        finalScoreText.text = "Final Score: " + gameManagerScript.getFinalScore();

        Time.timeScale = 0f;
    }

    public void unpauseGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
        gamePaused = false;
    }

    public void showMainMenu()
    {
        gameOverMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void showPauseMenu()
    {
        //look and see if the user paused the game on controller or keyboard
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Joystick1Button9))
        {
            //if the scene is loaded, allows player to pause
            if (sceneLoaded)
            {
                if (!gamePaused)
                {
                    pauseMenu.SetActive(true);

                    //actually pause the game
                    Time.timeScale = 0;
                    gamePaused = true;
                }
                else
                {
                    unpauseGame();
                }
            }
        }
    }
}
