using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip scoreSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private TMP_Text finalScoreText;

    private bool isGameOver = false;
    private int score = 0;
    private int bestScore = 0;

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void Start()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        bestScoreText.text = "BEST: " + bestScore;
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        finalScoreText.text = "SCORE: " + score;
        gameOverPanel.SetActive(true);

        audioSource.PlayOneShot(gameOverSound);
        Time.timeScale = 0f;
    }

    public void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
        audioSource.PlayOneShot(scoreSound);

        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();

            bestScoreText.text = "BEST: " + bestScore;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}