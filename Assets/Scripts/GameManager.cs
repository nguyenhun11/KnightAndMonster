using System;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;
    //private bool isGameOver = false;
    [SerializeField] GameObject GameOverUI;
    [SerializeField] GameObject GameWinUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScore();
        GameOverUI.SetActive(false);
        GameWinUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void AddScore(int point)
    {
        score = score + point;
        UpdateScore();
    }
    public void UpdateScore()
    {
        scoreText.text = score.ToString();
    }
    public void GameOver()
    {
        //isGameOver = true;
        score = 0;
        Time.timeScale = 0;
        GameOverUI.SetActive(true);
        RestartGame();
    }
    public void RestartGame()
    {
        //isGameOver=false;
        score = 0; 
        UpdateScore() ;
        Time.timeScale = 1;
        SceneManager.LoadScene("Game");

    }
    public void WinGame()
    {
        score = 0;
        Time.timeScale = 0;
        GameWinUI.SetActive(true);
    }
    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1;

    }
    
}
