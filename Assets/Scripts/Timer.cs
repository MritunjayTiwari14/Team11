using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;
    float elapsedTime;
    public GameOverScreen GameOverScreen;
    int maxPlatform = 0;
    bool isGameOver = false;

    public void GameOver()
    {
        GameOverScreen.Setup(maxPlatform);
    }

    void Update()
    {   
        if(remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else if(!isGameOver)
        {
            remainingTime = 0;
            isGameOver = true;
            GameOver();
        }
        
        int min = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        
        if(seconds <= 15) timerText.color = Color.red;
        else if(seconds <= 30) timerText.color = Color.yellow;

        timerText.text = string.Format("{0:00}:{1:00}", min, seconds);
    }
}
