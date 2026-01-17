using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{   

    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;
    float elapsedTime;

    public GameOverScreen GameOverScreen;

    void Update()
    {   
        if(remainingTime > 0) remainingTime -= Time.deltaTime;
        else remainingTime = 0;
        
        int min = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        if(seconds <= 30) timerText.color = Color.yellow;
        else if(seconds <= 15) timerText.color = Color.red;

        timerText.text = string.Format("{0:00}:{1:00}", min, seconds);
    }
}
