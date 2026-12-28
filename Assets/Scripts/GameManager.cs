using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text resultText;
    public GameObject restartButton;

    public int targetScore = 50;
    public float remainingTime = 60f;
    public int score = 0;
    public bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (resultText != null)
        {
            resultText.gameObject.SetActive(false);
        }

        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }

        UpdateUI();
    }

    void Update()
    {
        if (isGameOver)
        {
            return;
        }

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateUI();
            LoseGame("Sure Bitti!");
            return;
        }

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (isGameOver)
        {
            return;
        }

        score += amount;
        UpdateUI();

        if (score >= targetScore)
        {
            WinGame();
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Enerji: " + score + "/" + targetScore;
        }

        if (timerText != null)
        {
            timerText.text = "Sure: " + Mathf.CeilToInt(remainingTime);
        }
    }

    public void WinGame()
    {
        isGameOver = true;

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = "KACIS BASARILI!";
        }

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
    }

    public void LoseGame(string message)
    {
        isGameOver = true;
        Time.timeScale = 0f;

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = message;
        }

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}