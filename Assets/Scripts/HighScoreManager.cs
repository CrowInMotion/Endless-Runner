using System.Collections.Generic;
using UnityEngine;

public class HighScoreManager : MonoBehaviour
{
    private List<int> highScores = new List<int>();
    private const int maxHighScores = 5;

    void Awake()
    {
        loadScores();
    }

    private void loadScores()
    {
        highScores.Clear();

        for (int i = 0; i < maxHighScores; i++)
        {
            string key = "HighScore_" + i;

            if (PlayerPrefs.HasKey(key))
            {
                highScores.Add(PlayerPrefs.GetInt(key));
            }
        }

        sortScores();
    }

    public void addScore(int score)
    {
        highScores.Add(score);

        sortScores();
        saveScores();
    }

    private void sortScores()
    {
        highScores.Sort();
        highScores.Reverse();

        while (highScores.Count > maxHighScores)
        {
            highScores.RemoveAt(highScores.Count - 1);
        }
    }

    private void saveScores()
    {
        for (int i = 0; i < highScores.Count; i++)
        {
            PlayerPrefs.SetInt("HighScore_" + i, highScores[i]);
        }

        PlayerPrefs.Save();

        Debug.Log("High scores saved successfully.");
    }

    public List<int> getHighScores()
    {
        return new List<int>(highScores);
    }
}