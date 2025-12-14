using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayUIController : MonoBehaviour
{
    //Score
    public Text score;

    //HighScore
    [SerializeField]
    private Text highScore;

    private void OnEnable()
    {
        int HighScore = PlayerPrefs.GetInt("HighScore");
        string HighScoreText = $"HIGHSCORE: {HighScore}";
        highScore.text = HighScoreText;
        
    }

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
