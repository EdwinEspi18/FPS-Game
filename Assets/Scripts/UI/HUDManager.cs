using TMPro;
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text targetsText;

    [Header("Game End")]
    [SerializeField] GameObject endPanel;
    [SerializeField] TMP_Text endTitleText;
    [SerializeField] TMP_Text endSummaryText;

    void Start()
    {
        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += UpdateScore;
            UpdateScore(ScoreManager.Instance.CurrentScore);
        }

        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.OnHealthChanged += UpdateHealth;
            UpdateHealth(PlayerHealth.Instance.CurrentHealth, PlayerHealth.Instance.MaxHealth);
        }

        if (GameController.Instance != null)
        {
            GameController.Instance.OnRemainingTargetsChanged += UpdateTargets;
            GameController.Instance.OnGameEnded += ShowEnd;
            UpdateTargets(GameController.Instance.RemainingTargets, GameController.Instance.TotalTargets);
        }
    }

    void OnDestroy()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged -= UpdateScore;
        }

        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.OnHealthChanged -= UpdateHealth;
        }

        if (GameController.Instance != null)
        {
            GameController.Instance.OnRemainingTargetsChanged -= UpdateTargets;
            GameController.Instance.OnGameEnded -= ShowEnd;
        }
    }

    void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void UpdateHealth(int current, int max)
    {
        if (healthText != null)
        {
            healthText.text = "Vida: " + current + " / " + max;
        }
    }

    void UpdateTargets(int remaining, int total)
    {
        if (targetsText != null)
        {
            targetsText.text = "Objetivos: " + remaining + " / " + total;
        }
    }

    void ShowEnd(GameResult result)
    {
        if (endPanel != null)
        {
            endPanel.SetActive(true);
        }

        if (endTitleText != null)
        {
            endTitleText.text = result == GameResult.Win ? "Victoria" : "Derrota";
        }

        if (endSummaryText != null)
        {
            int score = ScoreManager.Instance != null ? ScoreManager.Instance.CurrentScore : 0;
            int health = PlayerHealth.Instance != null ? PlayerHealth.Instance.CurrentHealth : 0;
            endSummaryText.text = "Puntuacion final: " + score + "\nVida restante: " + health;
        }
    }
}
