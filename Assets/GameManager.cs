using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int score = 0;
    private int bestScore = 0;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public AudioClip scoreSound;
    private AudioSource audioSource;
    public TextMeshProUGUI gameOverScoreText;
    public TextMeshProUGUI bestScoreText;

    void Awake()
    {
        instance= this;
        bestScore = PlayerPrefs.GetInt("BestScore",0);
        gameOverPanel.SetActive(false);
        audioSource = GetComponent<AudioSource>();
        
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = score.ToString();
    }
    public void AddScore()
    {
        score++;
        if (scoreSound != null)
          audioSource.PlayOneShot(scoreSound);
    }
    public void GameOver()
    {
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }
        gameOverScoreText.text = "Score: "+ score.ToString();
        bestScoreText.text = "Best: " + bestScore.ToString();
        gameOverPanel.SetActive(true);
    }
    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
