using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GUIButtonHandler : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject pauseMenu;
    public GameObject gameOverMenu;
    public GameObject background;
    public Canvas topScores;
    private GameManager gameManagerScript;
    private HighScoreManager highScoreManager;
    private AudioSource audioSource;
    [SerializeField] private AudioSource musicSource;

    [SerializeField] private AudioClip buttonClickSound;

    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private AudioClip gameOverNoise;

    private bool sceneLoaded = false;
    private bool gamePaused = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        highScoreManager = GetComponent<HighScoreManager>();
        audioSource = GetComponent<AudioSource>();

        mainMenu.SetActive(true);
        background.SetActive(true);
        playMusic(menuMusic);

        audioSource.ignoreListenerPause = true;
        musicSource.ignoreListenerPause = true;

        //Start with pause and gameover menu's disabled
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);

        sceneLoaded = false;
        showTopScores();
    }

    // Update is called once per frame
    void Update()
    {
        showPauseMenu();
    }

    public void loadGame()
    {
        hideAllMenus();
        DontDestroyOnLoad(gameObject);

        gameManagerScript = null;

        SceneManager.LoadScene("Level01");

        gamePaused = false;
        Time.timeScale = 0f;
        AudioListener.pause = false;

        sceneLoaded = true;
        playMusic(gameplayMusic);
    }

    public void setGameManager(GameManager manager)
    {
        gameManagerScript = manager;
    }

    public void hideAllMenus()
    {
        mainMenu.SetActive(false);
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        background.SetActive(false);
        topScores.enabled = false;
    }

    public void exitGame()
    {
        Application.Quit();
        Debug.Log("Exit Application..");
    }

    //Called by showTopScores to ensure that scores are always up to date
    private void updateHighScores()
    {
        List<int> scores = highScoreManager.getHighScores();

        for (int i = 0; i < 5; i++)
        {
            TMP_Text scoreText = topScores.transform.Find("Text_Score" + (i + 1)).GetComponent<TMP_Text>();

            if (i < scores.Count)
            {
                scoreText.text = (i + 1) + ". " + scores[i];
            }
            else
            {
                scoreText.text = (i + 1) + ". ---";
            }
        }
    }

    private void showTopScores()
    {
        updateHighScores();
        topScores.enabled = true;
    }

    //Called by menu buttons to play the audioclip
    public void playButtonSound()
    {
        audioSource.PlayOneShot(buttonClickSound);
    }

    //Plays the music audioclip that is passed
    //This allows for different music during gameplay than in a menu
    private void playMusic(AudioClip music)
    {
        if (musicSource.clip == music && musicSource.isPlaying)
        {
            return;
        }

        musicSource.clip = music;
        musicSource.Play();
    }

    //This function ensures that no stray audio sources are still playing when returning to the main menu
    private void stopGameplayAudio()
    {
        AudioSource[] audioSources = FindObjectsByType<AudioSource>();

        foreach (AudioSource source in audioSources)
        {
            if (!source.transform.IsChildOf(transform))
            {
                source.Stop();
            }
        }
    }

    public void unpauseGame()
    {
        pauseMenu.SetActive(false);
        topScores.enabled = false;

        if (gameManagerScript != null)
        {
            gameManagerScript.showPopupScores();
        }

        Time.timeScale = 1f;
        AudioListener.pause = false;

        gamePaused = false;
    }

    public void showMainMenu()
    {
        hideAllMenus();

        if (gameManagerScript != null)
        {
            gameManagerScript.hideHUD();
        }

        sceneLoaded = false;
        gamePaused = false;

        Time.timeScale = 0f;

        stopGameplayAudio();

        background.SetActive(true);
        mainMenu.SetActive(true);

        showTopScores();
        playMusic(menuMusic);
    }

    public void showPauseMenu()
    {
        //look and see if the user paused the game on controller or keyboard
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Joystick1Button9))
        {
            //if the scene is loaded, allows player to pause
            if (sceneLoaded && !gameOverMenu.activeSelf && !mainMenu.activeSelf)
            {
                if (!gamePaused)
                {
                    pauseMenu.SetActive(true);
                    gameManagerScript.hidePopupScores();

                    showTopScores();

                    Time.timeScale = 0f;
                    AudioListener.pause = true;
                    gamePaused = true;
                }
                else
                {
                    unpauseGame();
                }
            }
        }
    }

    public void showGameOver()
    {
        if (gameOverMenu.activeSelf || gameManagerScript == null)
        {
            return;
        }

        hideAllMenus();
        stopGameplayAudio();

        gamePaused = false;

        audioSource.PlayOneShot(gameOverNoise);

        Time.timeScale = 0f;

        gameManagerScript.hidePopupScores();
        gameOverMenu.SetActive(true);

        Transform score = gameOverMenu.transform.Find("Score");
        TMP_Text scoreText = score.GetComponent<TMP_Text>();

        Transform distance = gameOverMenu.transform.Find("Distance");
        TMP_Text distanceText = distance.GetComponent<TMP_Text>();

        Transform finalScore = gameOverMenu.transform.Find("FinalScore");
        TMP_Text finalScoreText = finalScore.GetComponent<TMP_Text>();

        // Retrieves the final score
        int totalScore = gameManagerScript.getFinalScore();

        //Updates the game over menu with relevant text fields
        scoreText.text = "Score: " + gameManagerScript.getScore();
        distanceText.text = "Distance Bonus: x " + (gameManagerScript.getDistanceMultiplier().ToString("0.00")) + " (" + gameManagerScript.getDistance() + "m)";
        finalScoreText.text = "Final Score: " + totalScore;

        // Saves the final score
        highScoreManager.addScore(totalScore);

        showTopScores();
    }
}
