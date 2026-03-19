using System.Collections;
using System.Collections.Generic;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public GameObject GameOverScreen;
    public Text bestScoreText;

    private bool m_Started = false;
    private int m_Points;

    public string highScorePlayer;
    public int highScore;
    private bool isHighScoreDifferent;

    
    // Start is called before the first frame update
    void Start()
    {
        // Retrieves the save data from file
        LoadScore();

        ScoreText.text = $"Score : " + ScoreHandler.Instance.playerName + " : " + m_Points;
        isHighScoreDifferent = false;

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);
        
        int[] pointCountArray = new [] {1,1,2,2,5,5};
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        // Updates the current high score
        bestScoreText.text = "Best Score : " + highScorePlayer + " : " + highScore;
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Score : " + ScoreHandler.Instance.playerName + " : " + m_Points;

        // Checks if the point total is higher than current high score;
        if (m_Points > highScore)
        {
            isHighScoreDifferent = true;

            highScore = m_Points;

            highScorePlayer = ScoreHandler.Instance.playerName;
        }
    }

    public void GameOver()
    {
        GameOverScreen.SetActive(true);
        
        // Saves the high score if it was beaten in the last round
        if (isHighScoreDifferent)
        {
            SaveScore();
            Debug.Log("saving game");
        }
    }

    public void RestartButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MenuButton()
    {
        SceneManager.LoadScene(0);
    }

    // Save data
    [System.Serializable]
    class SaveData
    {
        public string highScorePlayer;
        public int highScore;
    }

    // Saves the score to a file
    public void SaveScore()
    {
        SaveData data = new SaveData();
        data.highScore = highScore;
        data.highScorePlayer = highScorePlayer;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    // Loads the score from a file
    public void LoadScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            highScore = data.highScore;
            highScorePlayer = data.highScorePlayer;
        }
    }
}
