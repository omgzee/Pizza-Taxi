
using JetBrains.Annotations;
using UnityEngine;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;


public class ScoreManager : MonoBehaviour
{
  [SerializeField] private TextMeshProUGUI myScoreText;
  [SerializeField] private int scoreCount=0;
  [SerializeField] private TextMeshProUGUI timerText;
  [SerializeField] private GameObject gameOverScreen;
    private float timerCount = 120f;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        UpdateScore();
        gameOverScreen.SetActive(false);
        
    }
    private void Update()
    {
        if (timerCount > 0)
        {
            timerCount-= Time.deltaTime;
        }
        else
        {
            timerCount = 0;
            gameOverScreen.SetActive(true);
            Time.timeScale = 0f;
            Debug.Log("Time's up!");
        }
        if (timerText != null)
        {
            int minutes = (int)(timerCount / 60);
            int seconds = (int)(timerCount % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

            

        
    }

    public void UpdateScore()
    {
        if (myScoreText != null)
        {
            myScoreText.text = "Score: " + scoreCount;
        }
    }
    public void AddScore(int scoreadd)
    {
        scoreCount = scoreCount + scoreadd;
        UpdateScore();
    }
    
    public void TryAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f; 
    }

   

}
