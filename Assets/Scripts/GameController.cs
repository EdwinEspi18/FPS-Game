using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameResult
{
    None,
    Win,
    Lose
}

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    [Header("Optional components disabled at end")]
    [SerializeField] MonoBehaviour[] disableOnGameEnd;

    [Header("Scene setup")]
    [SerializeField] bool autoFindTargets = true;
    [SerializeField] List<TargetDummy> predefinedTargets = new List<TargetDummy>();

    public event Action<int, int> OnRemainingTargetsChanged;
    public event Action<GameResult> OnGameEnded;

    public static bool GameIsPlaying => Instance != null && Instance.IsPlaying;

    public bool IsPlaying { get; private set; }
    public int TotalTargets { get; private set; }
    public int RemainingTargets { get; private set; }

    GameResult result = GameResult.None;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        SetupTargets();

        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.OnDeath += HandlePlayerDeath;
        }

        BeginGame();
    }

    void OnDestroy()
    {
        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.OnDeath -= HandlePlayerDeath;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    void SetupTargets()
    {
        List<TargetDummy> targetList = new List<TargetDummy>();

        if (autoFindTargets)
        {
            TargetDummy[] foundTargets = FindObjectsByType<TargetDummy>(FindObjectsSortMode.None);
            targetList.AddRange(foundTargets);
        }
        else
        {
            for (int i = 0; i < predefinedTargets.Count; i++)
            {
                if (predefinedTargets[i] != null)
                {
                    targetList.Add(predefinedTargets[i]);
                }
            }
        }

        TotalTargets = targetList.Count;
        RemainingTargets = targetList.Count;
        OnRemainingTargetsChanged?.Invoke(RemainingTargets, TotalTargets);
    }

    void BeginGame()
    {
        result = GameResult.None;
        IsPlaying = true;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }
    }

    void HandlePlayerDeath()
    {
        EndGame(GameResult.Lose);
    }

    public void NotifyTargetDestroyed(TargetDummy target)
    {
        if (!IsPlaying)
        {
            return;
        }

        RemainingTargets = Mathf.Max(0, RemainingTargets - 1);
        OnRemainingTargetsChanged?.Invoke(RemainingTargets, TotalTargets);

        if (RemainingTargets == 0)
        {
            EndGame(GameResult.Win);
        }
    }

    void EndGame(GameResult endResult)
    {
        if (!IsPlaying || result != GameResult.None)
        {
            return;
        }

        result = endResult;
        IsPlaying = false;

        for (int i = 0; i < disableOnGameEnd.Length; i++)
        {
            if (disableOnGameEnd[i] != null)
            {
                disableOnGameEnd[i].enabled = false;
            }
        }

        OnGameEnded?.Invoke(result);
    }

    public void RestartCurrentScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
