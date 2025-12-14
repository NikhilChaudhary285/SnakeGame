using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public SpriteRenderer PlayerSprite;
    public PlayerController playerController;

    [SerializeField]
    private GamePlayUIController gamePlayUIController;

    // ✅ ADD: Game State (required by FruitSpawner)
    public GameState gameState = GameState.GamePlay;

    // ✅ ADD: Fruits container (required by FruitSpawner)
    public Transform fruitsContainer;

    private int Score;

    private void Awake()
    {
        Debug.Log(PlayerPrefs.GetInt("HighScore"));

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void IncrementScore(int score)
    {
        Score += score;
        string ScoreText = $"SCORE: {Score}";
        gamePlayUIController.score.text = ScoreText;
    }

    void Start()
    {
    }

    void Update()
    {
    }

    private void OnDisable()
    {
        int HighScore = PlayerPrefs.GetInt("HighScore");

        if (Score > HighScore)
        {
            PlayerPrefs.SetInt("HighScore", Score);
        }
    }
}

public enum GameState
{
    MainMenu,
    GamePlay,
    GameOver
}
